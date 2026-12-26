using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Audio;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Events;
using ElementalBombs.Core.Stages;
using ElementalBombs.Input;
using ElementalBombs.Rendering;
using ElementalBombs.UI;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Scenes;

/// <summary>
/// Hosts one <see cref="StageRun"/>: feeds it the controller's commands, listens to its events for
/// sound and visual feedback, and draws it. The rules live in Core, not here.
/// </summary>
public sealed class RunScene : Scene
{
    private const float EndDelaySeconds = 1.8f;
    private const float BannerSeconds = 2.4f;

    private readonly RunSetup _setup;
    private readonly EventBus _events = new();
    private readonly StageRun _run;
    private readonly ArenaPalette _palette;
    private readonly PlayerController _controller;
    private readonly Menu _pauseMenu;
    private readonly RunEffects _effects = new();
    private readonly List<IDisposable> _subscriptions = new();
    private readonly List<SlidingCrate> _crates = new();

    private bool _paused;
    private float _time;
    private float _endTimer;
    private string? _banner;
    private Color _bannerColor;
    private float _bannerTimer;
    private RunEnded? _ending;

    /// <summary>Creates the run described by the setup.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public RunScene(GameServices services, RunSetup setup)
        : base(services)
    {
        _setup = setup;
        _run = new StageRun(setup.CreateMap(), setup.Rules, _events, GameServices.NewSeed());
        _palette = ArenaPalette.ForStage(setup.Stage is { } id ? StageCatalog.IndexOf(id) : setup.Arena);
        _controller = new PlayerController(Input);

        _pauseMenu = new Menu { Top = 300f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.restart"), Restart))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(_setup.ReturnTo)));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <inheritdoc />
    public override void Enter()
    {
        _effects.MotionEnabled = Services.Settings.VisualEffects;
        Listen<BombDropped>(_ => Services.Audio.Play(SoundCue.Drop));
        Listen<BombDenied>(_ => Services.Audio.Play(SoundCue.Denied));
        Listen<ElementSelected>(_ => Services.Audio.Play(SoundCue.Select));
        Listen<BombExploded>(OnExploded);
        Listen<BlockDestroyed>(gone => _effects.Burst(ArenaLayout.CenterOf(gone.Cell), SplinterColor(gone.Block), 12, 170f, ParticleShape.Piece));
        Listen<CratePushed>(OnCratePushed);
        Listen<WaterChanged>(water => _effects.Burst(ArenaLayout.CenterOf(water.Cell), new Color(190, 232, 250), 4, 70f));
        Listen<OilIgnited>(oil => _effects.Burst(ArenaLayout.CenterOf(oil.Cell), new Color(255, 170, 60), 3, 90f));
        Listen<GeneratorPowered>(generator =>
        {
            Services.Audio.Play(SoundCue.Generator);
            _effects.Burst(ArenaLayout.CenterOf(generator.Cell), ElementColors.Of(Element.Electric), 16, 150f, ParticleShape.Sparkle);
        });
        Listen<DoorsOpened>(_ =>
        {
            Services.Audio.Play(SoundCue.Open);
            ShowBanner(Text.Get("run.doorsOpen"), Theme.Good);
        });
        Listen<ExitOpened>(exit =>
        {
            Services.Audio.Play(SoundCue.Open);
            _effects.Burst(ArenaLayout.CenterOf(exit.Cell), Theme.Good, 24, 180f, ParticleShape.Sparkle);
            ShowBanner(Text.Get("run.exitOpen"), Theme.Good);
        });
        Listen<EnemyHeld>(held => Services.Audio.Play(SoundCue.Held, pitch: held.Effect == HitEffect.Frozen ? 0.4f : 0f));
        Listen<EnemyDefeated>(OnEnemyDefeated);
        Listen<PlayerHurt>(hurt =>
        {
            Services.Audio.Play(SoundCue.Hurt);
            _effects.Shake(10f);
            _effects.Burst(ArenaLayout.ToScreen(hurt.Position), Theme.Bad, 20, 170f);
            if (hurt.LivesLeft > 0)
            {
                ShowBanner(Text.Get($"hurt.{hurt.Cause}"), Theme.Bad);
            }
        });
        Listen<OutOfBombs>(_ => ShowBanner(Text.Get("run.outOfBombs"), Theme.Accent, seconds: 8f));
        Listen<RunEnded>(ended =>
        {
            _ending = ended;
            _endTimer = 0f;
            Services.Audio.Play(ended.Result.Cleared ? SoundCue.Cleared : SoundCue.Lost);
        });
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, StageRun.MaxStepSeconds);
        Services.SetMouseVisible(_paused);
        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if (!_run.IsOver)
        {
            if (Input.Pause || Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position)))
            {
                Pause();
                return;
            }

            if (Input.Restart)
            {
                Restart();
                return;
            }

            if (GameInfo.IsDebugBuild && (Input.DebugForceWin || Input.DebugForceLoss))
            {
                _run.ForceEnd(Input.DebugForceWin);
            }
        }

        _time += dt;
        _run.Update(dt, _controller.GetCommand(_run, dt));
        _effects.Update(dt);
        _bannerTimer = MathF.Max(0f, _bannerTimer - dt);
        _crates.RemoveAll(crate => crate.IsDone(_time));

        if (_ending is { } ending)
        {
            _endTimer += dt;
            if (_endTimer > EndDelaySeconds)
            {
                Services.Scenes.Switch(new ResultScene(Services, _setup, ending));
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var shake = _effects.ShakeOffset;
        ArenaArt.DrawFloor(renderer, _run, _palette, _time, shake);
        if (Services.Settings.BlastPreview)
        {
            DrawPreview(renderer);
        }

        ArenaArt.DrawBlocks(renderer, _run, _palette, _time, shake, cell => _crates.Any(crate => crate.To == cell));
        foreach (var crate in _crates)
        {
            ArenaArt.DrawBlock(renderer, Block.Crate, crate.PositionAt(_time) + shake, _palette, _time);
        }

        ArenaArt.DrawFires(renderer, _run, _time, shake);
        foreach (var bomb in _run.Bombs)
        {
            BombArt.DrawBomb(renderer, bomb, ArenaLayout.CenterOf(bomb.Cell) + shake, _time);
        }

        foreach (var enemy in _run.Enemies)
        {
            ActorArt.DrawEnemy(renderer, enemy, ArenaLayout.ToScreen(enemy.Position) + shake, _time);
        }

        DrawPlayer(renderer, shake);
        foreach (var blast in _run.Blasts)
        {
            foreach (var cell in blast.Cells)
            {
                BombArt.DrawBlast(renderer, blast, cell, shake);
            }
        }

        _effects.DrawParticles(renderer);
        ArenaArt.DrawSteam(renderer, _run, _time, shake);
        _effects.DrawTexts(renderer);
        RunHud.Draw(renderer, Text, _run, _setup, Services.Campaign, _time, Input.UsingTouch ? _controller.Stick : null);
        DrawMessages(renderer);

        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawWrapped(renderer.UiFont, Text.Get("debug.hint"), ArenaLayout.Left / 2f, 640f, ArenaLayout.Left - 20f, renderer.Theme.TextDim, 0.45f);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 170f), Color.White, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
            ScreenDrawing.DrawFooter(renderer, Text.Get(PlayerController.HelpKey(Input)));
        }
    }

    private Theme Theme => Services.Renderer.Theme;

    /// <summary>Opens the pause menu, unless the run is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _run.IsOver)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>A crate on its way: the rules move it at once, the eye needs a moment.</summary>
    private readonly record struct SlidingCrate(Cell From, Cell To, float Start)
    {
        private const float CellsPerSecond = 12f;

        public bool IsDone(float time) => (time - Start) * CellsPerSecond >= From.StepsTo(To);

        public Vector2 PositionAt(float time) =>
            Vector2.Lerp(ArenaLayout.CenterOf(From), ArenaLayout.CenterOf(To), Math.Clamp((time - Start) * CellsPerSecond / From.StepsTo(To), 0f, 1f));
    }

    private static Color SplinterColor(Block block) => block switch
    {
        Block.Crate => new Color(222, 164, 104),
        Block.IceBlock => new Color(178, 226, 246),
        Block.Flame => new Color(200, 200, 210),
        _ => new Color(150, 160, 180),
    };

    private void Listen<TEvent>(Action<TEvent> handler) => _subscriptions.Add(_events.Subscribe(handler));

    private void OnExploded(BombExploded blast)
    {
        var isCombination = BlastCatalog.ElementOf(blast.Kind) is null;

        // Each link of a chain sounds a little higher: the ear counts them.
        var pitch = MathF.Min(0.8f, (blast.ChainLink - 1) * 0.15f);
        Services.Audio.Play(isCombination ? SoundCue.Combination : CueOf(blast.Kind), pitch);
        _effects.Shake(isCombination ? 8f : 4f);
        var origin = ArenaLayout.CenterOf(blast.Origin);
        _effects.Burst(origin, ElementColors.Of(blast.Kind), isCombination ? 30 : 14, isCombination ? 260f : 180f, isCombination ? ParticleShape.Sparkle : ParticleShape.Ball);

        if (isCombination)
        {
            _effects.Float(origin, Text.Get($"blast.{blast.Kind}"), ElementColors.Of(blast.Kind));
            if (Services.Campaign.Discover(blast.Kind))
            {
                Services.SaveCampaign();
                ShowBanner(Text.Format("run.discovered", Text.Get($"blast.{blast.Kind}")), ElementColors.Of(blast.Kind));
            }
        }
        else if (blast.ChainLink > 2)
        {
            _effects.Float(origin, Text.Format("run.chain", blast.ChainLink), ElementColors.Of(blast.Kind));
        }
    }

    private static SoundCue CueOf(BlastKind kind) => kind switch
    {
        BlastKind.Ice => SoundCue.Ice,
        BlastKind.Electric => SoundCue.Electric,
        BlastKind.Air => SoundCue.Air,
        _ => SoundCue.Fire,
    };

    private void OnCratePushed(CratePushed crate)
    {
        _crates.Add(new SlidingCrate(crate.From, crate.To, _time));
        if (crate.Sank)
        {
            Services.Audio.Play(SoundCue.Splash);
            _effects.Burst(ArenaLayout.CenterOf(crate.To), new Color(110, 170, 226), 16, 140f);
        }
    }

    private void OnEnemyDefeated(EnemyDefeated enemy)
    {
        Services.Audio.Play(enemy.Cause == HarmCause.Drowned ? SoundCue.Splash : SoundCue.Defeated);
        var at = ArenaLayout.ToScreen(enemy.Position);
        var color = enemy.Cause is HarmCause.Drowned or HarmCause.Shattered ? new Color(178, 226, 246) : new Color(255, 214, 120);
        _effects.Burst(at, color, 18, 190f, ParticleShape.Sparkle);
        if (enemy.Cause != HarmCause.Blast)
        {
            _effects.Float(at, Text.Get($"defeat.{enemy.Cause}"), color);
        }
    }

    /// <summary>
    /// Marks what each bomb is going to reach. A bomb inside the reach of an earlier one will mix
    /// with it, so the marks show the combination, exactly as the rules will apply it.
    /// </summary>
    private void DrawPreview(Renderer renderer)
    {
        var opacity = 0.35f + 0.25f * MathF.Sin(_time * 8f);
        var kinds = new Dictionary<Bomb, BlastKind>();
        foreach (var bomb in _run.Bombs.OrderBy(bomb => bomb.FuseLeft))
        {
            if (!kinds.ContainsKey(bomb))
            {
                kinds[bomb] = bomb.Kind;
            }

            var kind = kinds[bomb];
            var cells = _run.PlanBlast(bomb.Cell, kind);
            foreach (var cell in cells)
            {
                BombArt.DrawPreview(renderer, cell, kind, opacity);
            }

            foreach (var other in _run.Bombs)
            {
                if (kind != BlastKind.Steam && !kinds.ContainsKey(other) && cells.Contains(other.Cell))
                {
                    kinds[other] = other.IsTriggered ? other.Kind : BlastCatalog.Combine(other.Element, kind);
                }
            }
        }
    }

    private void DrawPlayer(Renderer renderer, Vector2 shake)
    {
        if (_ending is { Result.Cleared: false } || (_run.ShieldLeft > 0f && _time * 10f % 2f < 0.8f))
        {
            return;
        }

        var center = ArenaLayout.ToScreen(_run.Player.Position) + shake;
        ActorArt.DrawPlayer(renderer, center, _run.Player.Facing, _time, _run.Player.IsMoving && !_run.IsOver, ElementColors.Of(_run.Selected));
    }

    private void DrawMessages(Renderer renderer)
    {
        if (_ending is { } ending)
        {
            var color = ending.Result.Cleared ? Theme.Good : Theme.Bad;
            renderer.FillRect(0f, 330f, 1280f, 100f, Color.Black * 0.7f);
            renderer.DrawTextCentered(renderer.TitleFont, Text.Get(ending.Result.Cleared ? "run.cleared" : "run.lost"), new Vector2(640f, 380f), color);
            return;
        }

        if (_bannerTimer > 0f && _banner is not null)
        {
            var alpha = MathF.Min(1f, _bannerTimer * 2f);
            var scale = MathF.Min(0.7f, 900f / renderer.MeasureWidth(renderer.UiFont, _banner));
            var width = renderer.MeasureWidth(renderer.UiFont, _banner, scale) + 40f;
            renderer.FillRect(640f - width / 2f, 102f, width, 36f, Color.Black * (0.78f * alpha));
            renderer.DrawTextCentered(renderer.UiFont, _banner, new Vector2(640f, 120f), _bannerColor * alpha, scale);
        }
    }

    private void ShowBanner(string text, Color color, float seconds = BannerSeconds)
    {
        _banner = text;

        // Banners sit on a dark strip in every theme, so the light theme needs brighter colors.
        _bannerColor = Color.Lerp(color, Color.White, 0.25f);
        _bannerTimer = seconds;
    }

    private void Resume()
    {
        _paused = false;
        Services.Audio.Play(SoundCue.MenuConfirm);
    }

    private void Restart() => Services.Scenes.Switch(new RunScene(Services, _setup));
}
