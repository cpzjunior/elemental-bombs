#:property PublishAot=false
// Generates src/ElementalBombs/Content/Lang/{en,pt-BR,es,it,de}.json from the table below.
// Every text lives in one place with all five languages side by side, so a key can never be
// added to one language and forgotten in another. Run from the repository root:
//
//     dotnet run scripts/generate-texts.cs
//
// Rules (checked by the tests): Latin-1 characters only (the fonts have nothing else), and
// placeholders {0}, {1}... must match across languages.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

var codes = new[] { "en", "pt-BR", "es", "it", "de" };

// Key, English, Portuguese (Brazil), Spanish, Italian, German.
var texts = new (string Key, string En, string Pt, string Es, string It, string De)[]
{
    ("language.choose", "Choose your language", "Escolha seu idioma", "Elige tu idioma", "Scegli la tua lingua", "Wähle deine Sprache"),

    // Main menu.
    ("menu.subtitle", "Chain reactions", "Reações em cadeia", "Reacciones en cadena", "Reazioni a catena", "Kettenreaktionen"),
    ("menu.campaign", "Campaign", "Campanha", "Campaña", "Campagna", "Kampagne"),
    ("menu.quickPlay", "Quick play", "Jogo rápido", "Partida rápida", "Partita veloce", "Schnelles Spiel"),
    ("menu.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("menu.quit", "Quit", "Sair", "Salir", "Esci", "Beenden"),
    ("quit.confirm", "Quit the game?", "Sair do jogo?", "¿Salir del juego?", "Uscire dal gioco?", "Spiel beenden?"),
    ("quit.yes", "Yes, quit", "Sim, sair", "Sí, salir", "Sì, esci", "Ja, beenden"),
    ("quit.no", "Cancel", "Cancelar", "Cancelar", "Annulla", "Abbrechen"),
    ("menu.hint", "Arrows: navigate  ·  Enter: select  ·  Esc: back", "Setas: navegar  ·  Enter: escolher  ·  Esc: voltar", "Flechas: navegar  ·  Enter: elegir  ·  Esc: volver", "Frecce: naviga  ·  Invio: scegli  ·  Esc: indietro", "Pfeile: wählen  ·  Enter: bestätigen  ·  Esc: zurück"),
    ("menu.hint.touch", "Tap: select  ·  Tap again or OK: confirm", "Toque: selecionar  ·  Toque de novo ou OK: confirmar", "Toque: seleccionar  ·  Otro toque u OK: confirmar", "Tocco: seleziona  ·  Altro tocco o OK: conferma", "Tippen: auswählen  ·  Nochmal oder OK: bestätigen"),

    // Options.
    ("options.title", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("options.language", "Language", "Idioma", "Idioma", "Lingua", "Sprache"),
    ("options.masterVolume", "Master volume", "Volume geral", "Volumen general", "Volume generale", "Gesamtlautstärke"),
    ("options.musicVolume", "Music", "Música", "Música", "Musica", "Musik"),
    ("options.sfxVolume", "Sound effects", "Efeitos sonoros", "Efectos de sonido", "Effetti sonori", "Soundeffekte"),
    ("options.display", "Display", "Tela", "Pantalla", "Schermo", "Anzeige"),
    ("options.theme", "Theme", "Tema", "Tema", "Tema", "Farbschema"),
    ("options.visualEffects", "Motion effects", "Efeitos de movimento", "Efectos de movimiento", "Effetti di movimento", "Bewegungseffekte"),
    ("options.visualEffects.help", "Screen shake and particles. Turn them off if motion bothers you.", "Tremor de tela e partículas. Desligue se o movimento incomodar.", "Temblor de pantalla y partículas. Desactívalos si el movimiento te molesta.", "Tremolio dello schermo e particelle. Disattivali se il movimento ti disturba.", "Bildschirmwackeln und Partikel. Schalte sie aus, wenn Bewegung dich stört."),
    ("options.blastPreview", "Blast preview", "Prévia da explosão", "Vista previa", "Anteprima esplosione", "Explosionsvorschau"),
    ("options.blastPreview.help", "Marks the cells each bomb is about to reach.", "Marca as células que cada bomba vai atingir.", "Marca las casillas que alcanzará cada bomba.", "Segna le caselle che ogni bomba raggiungerà.", "Markiert die Felder, die jede Bombe erreicht."),
    ("options.on", "On", "Ligado", "Sí", "Sì", "An"),
    ("options.off", "Off", "Desligado", "No", "No", "Aus"),
    ("options.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("display.windowed", "Window", "Janela", "Ventana", "Finestra", "Fenster"),
    ("display.fullscreen", "Fullscreen", "Tela cheia", "Pantalla completa", "Schermo intero", "Vollbild"),
    ("theme.Workshop", "Workshop", "Oficina", "Taller", "Officina", "Werkstatt"),
    ("theme.RetroGreen", "Retro green", "Verde retrô", "Verde retro", "Verde retrò", "Retro-Grün"),
    ("theme.Sunset", "Sunset", "Pôr do sol", "Atardecer", "Tramonto", "Sonnenuntergang"),
    ("theme.Paper", "Paper", "Papel", "Papel", "Carta", "Papier"),

    ("controls.keyboard", "Arrows/WASD: move  ·  Space: bomb  ·  1-4, Q/E: element  ·  R: restart  ·  Esc: pause", "Setas: mover  ·  Espaço: bomba  ·  1-4, Q/E: elemento  ·  R: reiniciar  ·  Esc: pausa", "Flechas: mover  ·  Espacio: bomba  ·  1-4, Q/E: elemento  ·  R: repetir  ·  Esc: pausa", "Frecce/WASD: muovi  ·  Spazio: bomba  ·  1-4, Q/E: elemento  ·  R: riprova  ·  Esc: pausa", "Pfeile: laufen  ·  Leertaste: Bombe  ·  1-4, Q/E: Element  ·  R: Neustart  ·  Esc: Pause"),
    ("controls.gamepad", "Stick or D-pad: move  ·  A: bomb  ·  LB/RB: element  ·  Y: restart  ·  Start: pause", "Analógico: mover  ·  A: bomba  ·  LB/RB: elemento  ·  Y: repetir  ·  Start: pausa", "Stick o cruceta: mover  ·  A: bomba  ·  LB/RB: elemento  ·  Y: reiniciar  ·  Start: pausa", "Levetta o croce: muovi  ·  A: bomba  ·  LB/RB: elemento  ·  Y: ricomincia  ·  Start: pausa", "Stick/Steuerkreuz: laufen  ·  A: Bombe  ·  LB/RB: Element  ·  Y: Neustart  ·  Start: Pause"),
    ("controls.touch", "Left thumb: move  ·  Right: bomb and element", "Polegar esquerdo: mover  ·  Direito: bomba e elemento", "Pulgar izquierdo: mover  ·  Derecho: bomba y elemento", "Pollice sinistro: muovi  ·  Destro: bomba ed elemento", "Linker Daumen: laufen  ·  Rechter: Bombe und Element"),

    // Screenshot and video capture (F2, F3).
    ("capture.screenshotSaved", "Screenshot saved", "Captura de tela salva", "Captura guardada", "Screenshot salvato", "Screenshot gespeichert"),
    ("capture.recordingStarted", "Recording... (F3 to stop)", "Gravando... (F3 para parar)", "Grabando... (F3 para parar)", "Registrazione... (F3 per fermare)", "Aufnahme... (F3 zum Beenden)"),
    ("capture.videoSaved", "Video saved", "Vídeo salvo", "Vídeo guardado", "Video salvato", "Video gespeichert"),
    ("capture.ffmpegMissing", "Recording needs ffmpeg installed", "A gravação precisa do ffmpeg instalado", "La grabación necesita ffmpeg instalado", "La registrazione richiede ffmpeg installato", "Die Aufnahme braucht installiertes ffmpeg"),
    ("capture.failed", "Capture failed", "A captura falhou", "La captura falló", "Cattura non riuscita", "Aufnahme fehlgeschlagen"),
    ("saves.temporary", "Saves are in a temporary folder and may be lost", "Os saves estão em uma pasta temporária e podem se perder", "Las partidas están en una carpeta temporal y pueden perderse", "I salvataggi sono in una cartella temporanea e possono andare persi", "Spielstände liegen in einem temporären Ordner und können verloren gehen"),

    // Elements and combinations.
    ("element.Fire", "Fire", "Fogo", "Fuego", "Fuoco", "Feuer"),
    ("element.Ice", "Ice", "Gelo", "Hielo", "Ghiaccio", "Eis"),
    ("element.Electric", "Electric", "Elétrica", "Eléctrica", "Elettrica", "Strom"),
    ("element.Air", "Air", "Ar", "Aire", "Aria", "Luft"),
    ("blast.Steam", "Steam", "Vapor", "Vapor", "Vapore", "Dampf"),
    ("blast.Plasma", "Plasma", "Plasma", "Plasma", "Plasma", "Plasma"),
    ("blast.Blizzard", "Blizzard", "Nevasca", "Ventisca", "Bufera", "Blizzard"),
    ("blast.Firestorm", "Firestorm", "Tempestade de fogo", "Tormenta de fuego", "Tempesta di fuoco", "Feuersturm"),
    ("blast.FrostGust", "Frost gust", "Rajada gélida", "Ráfaga helada", "Raffica gelida", "Frostböe"),
    ("blast.Thunderstorm", "Thunderstorm", "Trovoada", "Tormenta eléctrica", "Temporale", "Gewitter"),

    // Enemies.
    ("enemy.Wanderer", "Wanderer", "Errante", "Errante", "Errante", "Streuner"),
    ("enemy.Hunter", "Hunter", "Caçador", "Cazador", "Cacciatore", "Jäger"),
    ("enemy.Ember", "Ember", "Brasa", "Brasa", "Brace", "Glut"),
    ("enemy.Armored", "Armored", "Blindado", "Blindado", "Corazzato", "Panzer"),
    ("defeat.Blast", "Blown up", "Explodiu", "Explotó", "Esploso", "Gesprengt"),
    ("defeat.BurningOil", "Burned", "Queimado", "Quemado", "Bruciato", "Verbrannt"),
    ("defeat.Drowned", "Splash!", "Tchibum!", "¡Al agua!", "Splash!", "Platsch!"),
    ("defeat.Shattered", "Shattered!", "Estilhaçado!", "¡Hecho añicos!", "In frantumi!", "Zersplittert!"),
    ("defeat.Touch", "Caught", "Pego", "Atrapado", "Preso", "Erwischt"),
    ("hurt.Blast", "Caught in an explosion", "Atingido por uma explosão", "Alcanzado por una explosión", "Colpito da un'esplosione", "Von einer Explosion erwischt"),
    ("hurt.BurningOil", "Burned by the oil", "Queimado pelo óleo", "Quemado por el aceite", "Bruciato dall'olio", "Vom Öl verbrannt"),
    ("hurt.Drowned", "The ice melted under your feet", "O gelo derreteu sob seus pés", "El hielo se derritió bajo tus pies", "Il ghiaccio si è sciolto sotto i tuoi piedi", "Das Eis schmolz unter deinen Füßen"),
    ("hurt.Shattered", "Shattered", "Estilhaçado", "Hecho añicos", "In frantumi", "Zersplittert"),
    ("hurt.Touch", "Caught by an enemy", "Pego por um inimigo", "Atrapado por un enemigo", "Preso da un nemico", "Von einem Gegner erwischt"),

    // Campaign.
    ("campaign.title", "Campaign", "Campanha", "Campaña", "Campagna", "Kampagne"),
    ("campaign.help", "Every stage has more than one solution. Stars open the next ones.", "Toda fase tem mais de uma solução. Estrelas abrem as próximas.", "Cada nivel tiene más de una solución. Las estrellas abren los siguientes.", "Ogni livello ha più di una soluzione. Le stelle aprono i successivi.", "Jedes Level hat mehr als eine Lösung. Sterne öffnen die nächsten."),
    ("campaign.par", "Par: {0}  ·  Bombs: {1}", "Meta: {0}  ·  Bombas: {1}", "Meta: {0}  ·  Bombas: {1}", "Meta: {0}  ·  Bombe: {1}", "Ziel: {0}  ·  Bomben: {1}"),
    ("campaign.best", "Best: {0}  ·  Bombs: {1}", "Recorde: {0}  ·  Bombas: {1}", "Récord: {0}  ·  Bombas: {1}", "Record: {0}  ·  Bombe: {1}", "Rekord: {0}  ·  Bomben: {1}"),
    ("campaign.needs", "Needs {0} stars", "Exige {0} estrelas", "Requiere {0} estrellas", "Servono {0} stelle", "Braucht {0} Sterne"),
    ("campaign.needs.one", "Needs 1 star", "Exige 1 estrela", "Requiere 1 estrella", "Serve 1 stella", "Braucht 1 Stern"),
    ("campaign.locked.help", "Collect {0} stars in total to open this stage.", "Junte {0} estrelas no total para abrir esta fase.", "Reúne {0} estrellas en total para abrir este nivel.", "Raccogli {0} stelle in totale per aprire questo livello.", "Sammle insgesamt {0} Sterne, um dieses Level zu öffnen."),
    ("campaign.locked.help.one", "Collect 1 star to open this stage.", "Consiga 1 estrela para abrir esta fase.", "Consigue 1 estrella para abrir este nivel.", "Ottieni 1 stella per aprire questo livello.", "Hole 1 Stern, um dieses Level zu öffnen."),
    ("campaign.reset", "Reset progress", "Apagar progresso", "Borrar progreso", "Azzera progressi", "Fortschritt löschen"),
    ("campaign.resetConfirm", "Press again to erase", "Aperte de novo para apagar", "Pulsa otra vez para borrar", "Premi di nuovo per azzerare", "Nochmal drücken zum Löschen"),
    ("campaign.resetConfirm.touch", "OK again to erase", "OK de novo para apagar", "OK otra vez para borrar", "OK di nuovo per azzerare", "Nochmal OK zum Löschen"),
    ("campaign.reset.help", "Erases stars, records and discovered combinations.", "Apaga estrelas, recordes e combinações descobertas.", "Borra estrellas, récords y combinaciones descubiertas.", "Cancella stelle, record e combinazioni scoperte.", "Löscht Sterne, Rekorde und entdeckte Kombinationen."),
    ("campaign.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),

    // Stages: name, short description (campaign panel) and what is new (briefing).
    ("stage.FirstSpark", "First Spark", "Primeira Faísca", "Primera chispa", "Prima scintilla", "Erster Funke"),
    ("stage.FirstSpark.description", "Crates block the rooms. Fire opens them.", "Caixas fecham as salas. O fogo abre.", "Las cajas cierran las salas. El fuego las abre.", "Le casse chiudono le stanze. Il fuoco le apre.", "Kisten versperren die Räume. Feuer öffnet sie."),
    ("stage.FirstSpark.help", "Fire burns crates. Drop a bomb next to one, step out of the marked cells and wait. Your own explosion hurts you too.", "Fogo queima caixas. Solte uma bomba ao lado de uma, saia das células marcadas e espere. Sua própria explosão também fere você.", "El fuego quema cajas. Suelta una bomba junto a una, sal de las casillas marcadas y espera. Tu propia explosión también te hiere.", "Il fuoco brucia le casse. Posa una bomba accanto a una, esci dalle caselle segnate e aspetta. La tua esplosione ferisce anche te.", "Feuer verbrennt Kisten. Lege eine Bombe daneben, verlasse die markierten Felder und warte. Deine Explosion verletzt auch dich."),
    ("stage.Infestation", "Infestation", "Infestação", "Plaga", "Infestazione", "Plage"),
    ("stage.Infestation.description", "The first enemies. Clear them all.", "Os primeiros inimigos. Elimine todos.", "Los primeros enemigos. Elimínalos a todos.", "I primi nemici. Eliminali tutti.", "Die ersten Gegner. Besiege sie alle."),
    ("stage.Infestation.help", "Wanderers walk without a goal, but touching one costs a life. The exit opens when nobody is left. A bomb blocks the way: use it to trap them.", "Errantes andam sem rumo, mas tocar em um custa uma vida. A saída abre quando não sobra ninguém. Uma bomba fecha a passagem: use isso para encurralar.", "Los errantes caminan sin rumbo, pero tocar uno cuesta una vida. La salida se abre cuando no queda nadie. Una bomba cierra el paso: úsala para acorralarlos.", "Gli erranti vagano senza meta, ma toccarne uno costa una vita. L'uscita si apre quando non resta nessuno. Una bomba blocca il passaggio: usala per intrappolarli.", "Streuner laufen ziellos umher, aber eine Berührung kostet ein Leben. Der Ausgang öffnet sich, wenn keiner übrig ist. Bomben versperren den Weg: Nutze das als Falle."),
    ("stage.ThinIce", "Thin Ice", "Gelo Fino", "Hielo fino", "Ghiaccio sottile", "Dünnes Eis"),
    ("stage.ThinIce.description", "A lake and a flame stand in the way.", "Um lago e uma chama no caminho.", "Un lago y una llama en el camino.", "Un lago e una fiamma sulla strada.", "Ein See und eine Flamme im Weg."),
    ("stage.ThinIce.help", "Ice freezes water into a bridge and puts out flames. Fire melts ice again, so do not stand on a bridge when something burns.", "Gelo congela a água, que vira ponte, e apaga chamas. Fogo derrete o gelo de novo: não fique na ponte quando algo queimar.", "El hielo congela el agua, que se vuelve puente, y apaga llamas. El fuego lo derrite: no te quedes en el puente si algo arde.", "Il ghiaccio congela l'acqua in un ponte e spegne le fiamme. Il fuoco lo scioglie: non restare sul ponte se qualcosa brucia.", "Eis friert Wasser zu einer Brücke und löscht Flammen. Feuer schmilzt es wieder: Steh nicht auf der Brücke, wenn etwas brennt."),
    ("stage.LiveWire", "Live Wire", "Fio Desencapado", "Cable pelado", "Filo scoperto", "Unter Strom"),
    ("stage.LiveWire.description", "Two generators keep the door shut.", "Dois geradores mantêm a porta fechada.", "Dos generadores mantienen la puerta cerrada.", "Due generatori tengono chiusa la porta.", "Zwei Generatoren halten die Tür zu."),
    ("stage.LiveWire.help", "Electricity runs through water, metal plates and metal blocks, as far as they go. Power every generator to open the doors. It stuns enemies, and kills them in puddles.", "Eletricidade corre por água, placas e blocos de metal, até onde forem. Ligue todos os geradores para abrir as portas. Ela atordoa inimigos e os mata em poças.", "La electricidad corre por agua, placas y bloques de metal, hasta donde lleguen. Enciende todos los generadores para abrir las puertas. Aturde enemigos y los mata en charcos.", "L'elettricità corre in acqua, piastre e blocchi di metallo, fin dove arrivano. Accendi tutti i generatori per aprire le porte. Stordisce i nemici e li uccide nelle pozze.", "Strom fließt durch Wasser, Metallplatten und Metallblöcke, so weit sie reichen. Schalte alle Generatoren ein, um die Türen zu öffnen. Er betäubt Gegner und tötet sie in Pfützen."),
    ("stage.Headwind", "Headwind", "Vento Contrário", "Viento en contra", "Vento contrario", "Gegenwind"),
    ("stage.Headwind.description", "Water, crates and a lot of wind.", "Água, caixas e muito vento.", "Agua, cajas y mucho viento.", "Acqua, casse e molto vento.", "Wasser, Kisten und viel Wind."),
    ("stage.Headwind.help", "Air does not hurt anybody: it pushes crates and enemies away. A crate that falls into deep water becomes a bridge. An enemy that falls does not.", "Ar não fere ninguém: empurra caixas e inimigos. Uma caixa que cai na água funda vira ponte. Um inimigo que cai, não.", "El aire no hiere a nadie: empuja cajas y enemigos. Una caja que cae en agua profunda se vuelve puente. Un enemigo, no.", "L'aria non ferisce nessuno: spinge casse e nemici. Una cassa che cade nell'acqua profonda diventa un ponte. Un nemico, no.", "Luft verletzt niemanden: Sie schiebt Kisten und Gegner weg. Eine Kiste, die ins tiefe Wasser fällt, wird zur Brücke. Ein Gegner nicht."),
    ("stage.LongFuse", "Long Fuse", "Pavio Longo", "Mecha larga", "Miccia lunga", "Lange Lunte"),
    ("stage.LongFuse.description", "Six crates and only one bomb needed.", "Seis caixas, e uma bomba basta.", "Seis cajas, y una bomba basta.", "Sei casse, e basta una bomba.", "Sechs Kisten, und eine Bombe genügt."),
    ("stage.LongFuse.help", "Oil carries fire from cell to cell, lights crates and sets off bombs. A burning crate lights the oil beside it.", "Óleo leva o fogo de célula em célula, acende caixas e detona bombas. Uma caixa em chamas acende o óleo ao lado.", "El aceite lleva el fuego de casilla en casilla, enciende cajas y detona bombas. Una caja en llamas enciende el aceite de al lado.", "L'olio porta il fuoco di casella in casella, accende le casse e fa esplodere le bombe. Una cassa in fiamme accende l'olio accanto.", "Öl trägt Feuer von Feld zu Feld, entzündet Kisten und zündet Bomben. Eine brennende Kiste entzündet das Öl daneben."),
    ("stage.Meltdown", "Meltdown", "Derretimento", "Fusión", "Fusione", "Kernschmelze"),
    ("stage.Meltdown.description", "Metal walls. No single bomb breaks them.", "Paredes de metal. Nenhuma bomba sozinha as quebra.", "Paredes de metal. Ninguna bomba sola las rompe.", "Pareti di metallo. Nessuna bomba da sola le rompe.", "Metallwände. Keine einzelne Bombe bricht sie."),
    ("stage.Meltdown.help", "A bomb reached by an explosion goes off too. If the elements differ, they mix. Fire and electricity make plasma, which breaks metal.", "Uma bomba atingida por uma explosão também explode. Se os elementos forem diferentes, eles se combinam. Fogo e eletricidade viram plasma, que quebra metal.", "Una bomba alcanzada por una explosión también estalla. Si los elementos son distintos, se combinan. Fuego y electricidad crean plasma, que rompe metal.", "Una bomba raggiunta da un'esplosione esplode anch'essa. Se gli elementi sono diversi, si combinano. Fuoco ed elettricità creano plasma, che rompe il metallo.", "Eine Bombe, die von einer Explosion erreicht wird, geht auch hoch. Verschiedene Elemente mischen sich. Feuer und Strom ergeben Plasma, das Metall bricht."),
    ("stage.Fogbound", "Fogbound", "Neblina", "Entre la niebla", "Nella nebbia", "Im Nebel"),
    ("stage.Fogbound.description", "Two armored guards. You may not need to fight.", "Dois guardas blindados. Talvez não precise lutar.", "Dos guardias blindados. Quizá no haga falta luchar.", "Due guardie corazzate. Forse non serve combattere.", "Zwei gepanzerte Wachen. Vielleicht geht es ohne Kampf."),
    ("stage.Fogbound.help", "Armored enemies always know where you are and only take damage while frozen, or from plasma. Fire and ice make steam: nobody sees you inside the cloud.", "Blindados sempre sabem onde você está e só sofrem dano congelados, ou com plasma. Fogo e gelo viram vapor: ninguém vê você dentro da nuvem.", "Los blindados siempre saben dónde estás y solo sufren daño congelados, o con plasma. Fuego y hielo crean vapor: nadie te ve dentro de la nube.", "I corazzati sanno sempre dove sei e subiscono danni solo da congelati, o dal plasma. Fuoco e ghiaccio creano vapore: nessuno ti vede nella nuvola.", "Panzer wissen immer, wo du bist, und nehmen nur gefroren Schaden, oder durch Plasma. Feuer und Eis ergeben Dampf: In der Wolke sieht dich niemand."),
    ("stage.ColdSnap", "Cold Snap", "Onda de Frio", "Ola de frío", "Ondata di gelo", "Kälteeinbruch"),
    ("stage.ColdSnap.description", "Fire creatures in a cold place.", "Criaturas de fogo em um lugar frio.", "Criaturas de fuego en un lugar frío.", "Creature di fuoco in un posto freddo.", "Feuerwesen an einem kalten Ort."),
    ("stage.ColdSnap.help", "Embers charge when you are in a straight line; ice kills them. Ice and air make a frost gust: it freezes enemies and throws them against the wall.", "Brasas disparam quando você está em linha reta; o gelo as mata. Gelo e ar viram rajada gélida: congela inimigos e os joga contra a parede.", "Las brasas embisten si estás en línea recta; el hielo las mata. Hielo y aire crean una ráfaga helada: congela enemigos y los lanza contra la pared.", "Le braci caricano se sei in linea retta; il ghiaccio le uccide. Ghiaccio e aria creano una raffica gelida: congela i nemici e li scaglia contro il muro.", "Glut stürmt los, wenn du in gerader Linie stehst; Eis tötet sie. Eis und Luft ergeben eine Frostböe: Sie friert Gegner ein und schleudert sie an die Wand."),
    ("stage.Whiteout", "Whiteout", "Brancura Total", "Blancura total", "Bianco totale", "Schneeblind"),
    ("stage.Whiteout.description", "Four flames and not enough ice.", "Quatro chamas e gelo de menos.", "Cuatro llamas y poco hielo.", "Quattro fiamme e poco ghiaccio.", "Vier Flammen und zu wenig Eis."),
    ("stage.Whiteout.help", "Ice and electricity make a blizzard: it freezes a whole square around the bomb. Walls and other obstacles do not stop it.", "Gelo e eletricidade viram nevasca: congela um quadrado inteiro em volta da bomba. Paredes e outros obstáculos não a seguram.", "Hielo y electricidad crean una ventisca: congela todo un cuadrado alrededor de la bomba. Ni paredes ni obstáculos la detienen.", "Ghiaccio ed elettricità creano una bufera: congela un intero quadrato intorno alla bomba. Muri e ostacoli non la fermano.", "Eis und Strom ergeben einen Blizzard: Er friert ein ganzes Quadrat um die Bombe ein. Wände und Hindernisse halten ihn nicht auf."),
    ("stage.StormCell", "Storm Cell", "Célula de Tempestade", "Célula de tormenta", "Cella temporalesca", "Gewitterzelle"),
    ("stage.StormCell.description", "Generators sealed behind walls.", "Geradores lacrados atrás de paredes.", "Generadores sellados tras las paredes.", "Generatori sigillati dietro i muri.", "Generatoren hinter dicken Wänden."),
    ("stage.StormCell.help", "Electricity and air make a thunderstorm: lightning strikes every enemy and generator up to five cells away, even behind walls.", "Eletricidade e ar viram trovoada: raios atingem todo inimigo e gerador a até cinco células, mesmo atrás de paredes.", "Electricidad y aire crean una tormenta eléctrica: los rayos alcanzan a todo enemigo y generador a cinco casillas, incluso tras las paredes.", "Elettricità e aria creano un temporale: i fulmini colpiscono ogni nemico e generatore entro cinque caselle, anche dietro i muri.", "Strom und Luft ergeben ein Gewitter: Blitze treffen jeden Gegner und Generator im Umkreis von fünf Feldern, auch hinter Wänden."),
    ("stage.Laboratory", "Laboratory", "Laboratório", "Laboratorio", "Laboratorio", "Labor"),
    ("stage.Laboratory.description", "Every element, every enemy.", "Todos os elementos, todos os inimigos.", "Todos los elementos, todos los enemigos.", "Tutti gli elementi, tutti i nemici.", "Alle Elemente, alle Gegner."),
    ("stage.Laboratory.help", "The last combination: fire and air make a firestorm, with flames that turn corners. Defeat everybody and power the generator to leave.", "A última combinação: fogo e ar viram tempestade de fogo, com chamas que dobram esquinas. Derrote todos e ligue o gerador para sair.", "La última combinación: fuego y aire crean una tormenta de fuego, con llamas que doblan esquinas. Derrota a todos y enciende el generador para salir.", "L'ultima combinazione: fuoco e aria creano una tempesta di fuoco, con fiamme che girano gli angoli. Sconfiggi tutti e accendi il generatore per uscire.", "Die letzte Kombination: Feuer und Luft ergeben einen Feuersturm, dessen Flammen um Ecken gehen. Besiege alle und schalte den Generator ein, um zu gehen."),

    // Briefing.
    ("intro.stage", "Stage {0}", "Fase {0}", "Nivel {0}", "Livello {0}", "Level {0}"),
    ("intro.start", "Start", "Começar", "Empezar", "Inizia", "Los"),
    ("intro.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("intro.noEnemies", "No enemies here", "Nenhum inimigo aqui", "Aquí no hay enemigos", "Nessun nemico qui", "Keine Gegner hier"),
    ("intro.stars", "Stars: leave  ·  time up to {0}  ·  bombs up to {1}", "Estrelas: sair  ·  tempo até {0}  ·  bombas até {1}", "Estrellas: salir  ·  tiempo hasta {0}  ·  bombas hasta {1}", "Stelle: uscire  ·  tempo entro {0}  ·  bombe fino a {1}", "Sterne: entkommen  ·  Zeit bis {0}  ·  Bomben bis {1}"),
    ("goal.exit", "Reach the exit", "Chegue à saída", "Llega a la salida", "Raggiungi l'uscita", "Erreiche den Ausgang"),
    ("goal.enemies", "Defeat every enemy, then reach the exit", "Derrote todos os inimigos e chegue à saída", "Derrota a todos los enemigos y llega a la salida", "Sconfiggi tutti i nemici e raggiungi l'uscita", "Besiege alle Gegner und erreiche den Ausgang"),

    // During a run.
    ("hud.arena", "Arena {0}", "Arena {0}", "Arena {0}", "Arena {0}", "Arena {0}"),
    ("hud.enemies", "Enemies: {0}", "Inimigos: {0}", "Enemigos: {0}", "Nemici: {0}", "Gegner: {0}"),
    ("hud.generators", "Generators off: {0}", "Geradores desligados: {0}", "Generadores apagados: {0}", "Generatori spenti: {0}", "Generatoren aus: {0}"),
    ("hud.exitOpen", "Exit open", "Saída aberta", "Salida abierta", "Uscita aperta", "Ausgang offen"),
    ("hud.par", "par {0}", "meta {0}", "meta {0}", "obiettivo {0}", "Ziel {0}"),
    ("hud.bombs", "Bombs: {0}", "Bombas: {0}", "Bombas: {0}", "Bombe: {0}", "Bomben: {0}"),
    ("run.doorsOpen", "The doors are open", "As portas abriram", "Las puertas se abrieron", "Le porte sono aperte", "Die Türen sind offen"),
    ("run.exitOpen", "The exit is open", "A saída abriu", "La salida se abrió", "L'uscita è aperta", "Der Ausgang ist offen"),
    ("run.discovered", "New combination: {0}", "Nova combinação: {0}", "Nueva combinación: {0}", "Nuova combinazione: {0}", "Neue Kombination: {0}"),
    ("run.chain", "Chain x{0}", "Cadeia x{0}", "Cadena x{0}", "Catena x{0}", "Kette x{0}"),
    ("run.outOfBombs", "No bombs left. Restart: R (gamepad: Y)", "Acabaram as bombas. Reiniciar: R (controle: Y)", "Sin bombas. Reiniciar: R (mando: Y)", "Bombe finite. Ricomincia: R (gamepad: Y)", "Keine Bomben mehr. Neustart: R (Gamepad: Y)"),
    ("run.cleared", "Cleared!", "Concluída!", "¡Superado!", "Superato!", "Geschafft!"),
    ("run.lost", "Out of lives", "Sem vidas", "Sin vidas", "Vite esaurite", "Keine Leben mehr"),
    ("debug.hint", "Debug: F9 win, F10 lose", "Debug: F9 vence, F10 perde", "Debug: F9 gana, F10 pierde", "Debug: F9 vince, F10 perde", "Debug: F9 Sieg, F10 Aus"),
    ("pause.title", "Paused", "Pausa", "Pausa", "Pausa", "Pause"),
    ("pause.resume", "Resume", "Continuar", "Continuar", "Riprendi", "Weiter"),
    ("pause.restart", "Restart", "Reiniciar", "Reiniciar", "Ricomincia", "Neustart"),
    ("pause.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("pause.quit", "Leave", "Sair da fase", "Salir del nivel", "Esci dal livello", "Verlassen"),

    // Result.
    ("result.star.exit", "Exit", "Saída", "Salida", "Uscita", "Ausgang"),
    ("result.star.time", "Time {0} / {1}", "Tempo {0} / {1}", "Tiempo {0} / {1}", "Tempo {0} / {1}", "Zeit {0} / {1}"),
    ("result.star.bombs", "Bombs {0} / {1}", "Bombas {0} / {1}", "Bombas {0} / {1}", "Bombe {0} / {1}", "Bomben {0} / {1}"),
    ("result.chain", "Longest chain: {0}", "Maior cadeia: {0}", "Cadena más larga: {0}", "Catena più lunga: {0}", "Längste Kette: {0}"),
    ("result.newRecord", "New record!", "Novo recorde!", "¡Nuevo récord!", "Nuovo record!", "Neuer Rekord!"),
    ("result.unlocked", "Unlocked: {0}", "Liberada: {0}", "Desbloqueado: {0}", "Sbloccato: {0}", "Freigeschaltet: {0}"),
    ("result.quickPlayNote", "Quick play does not change the campaign.", "O jogo rápido não altera a campanha.", "La partida rápida no cambia la campaña.", "La partita veloce non cambia la campagna.", "Das schnelle Spiel ändert die Kampagne nicht."),
    ("result.next", "Next: {0}", "Próxima: {0}", "Siguiente: {0}", "Prossimo: {0}", "Weiter: {0}"),
    ("result.retry", "Try again", "Tentar de novo", "Otra vez", "Riprova", "Nochmal"),
    ("result.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),

    // Quick play.
    ("quick.title", "Quick play", "Jogo rápido", "Partida rápida", "Partita veloce", "Schnelles Spiel"),
    ("quick.enemies", "Enemies", "Inimigos", "Enemigos", "Nemici", "Gegner"),
    ("quick.enemies.help", "Easy: wanderers. Normal: hunters and embers too. Hard: armored ones join.", "Fácil: errantes. Normal: também caçadores e brasas. Difícil: entram os blindados.", "Fácil: errantes. Normal: también cazadores y brasas. Difícil: se suman los blindados.", "Facile: erranti. Normale: anche cacciatori e braci. Difficile: arrivano i corazzati.", "Leicht: Streuner. Normal: auch Jäger und Glut. Schwer: Panzer kommen dazu."),
    ("enemies.Easy", "Easy", "Fácil", "Fácil", "Facile", "Leicht"),
    ("enemies.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("enemies.Hard", "Hard", "Difícil", "Difícil", "Difficile", "Schwer"),
    ("quick.crates", "Crates", "Caixas", "Cajas", "Casse", "Kisten"),
    ("quick.crates.help", "How much stands between you and them.", "Quanta coisa fica entre você e eles.", "Cuántas cosas hay entre tú y ellos.", "Quanta roba c'è tra te e loro.", "Wie viel zwischen dir und ihnen steht."),
    ("crates.Few", "Few", "Poucas", "Pocas", "Poche", "Wenige"),
    ("crates.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("crates.Many", "Many", "Muitas", "Muchas", "Molte", "Viele"),
    ("quick.range", "Blast range", "Alcance", "Alcance", "Portata", "Reichweite"),
    ("quick.range.help", "How many cells a plain explosion reaches.", "Quantas células uma explosão simples alcança.", "Cuántas casillas alcanza una explosión simple.", "Quante caselle raggiunge un'esplosione semplice.", "Wie viele Felder eine einfache Explosion erreicht."),
    ("quick.lives", "Lives", "Vidas", "Vidas", "Vite", "Leben"),
    ("quick.lives.help", "Lives at the start.", "Vidas no começo.", "Vidas al empezar.", "Vite all'inizio.", "Leben zu Beginn."),
    ("quick.arena", "Arena", "Arena", "Arena", "Arena", "Arena"),
    ("quick.arena.new", "Always new", "Sempre nova", "Siempre nueva", "Sempre nuova", "Immer neu"),
    ("quick.arena.help", "The same number, enemies and crates always give the same arena.", "O mesmo número, com os mesmos inimigos e caixas, dá sempre a mesma arena.", "El mismo número, con los mismos enemigos y cajas, da siempre la misma arena.", "Lo stesso numero, con gli stessi nemici e casse, dà sempre la stessa arena.", "Gleiche Nummer, Gegner und Kisten ergeben immer dieselbe Arena."),
    ("quick.start", "Start", "Começar", "Empezar", "Inizia", "Los"),
    ("quick.start.help", "Every element, without limits.", "Todos os elementos, sem limites.", "Todos los elementos, sin límites.", "Tutti gli elementi, senza limiti.", "Alle Elemente, ohne Limit."),
    ("quick.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("quick.back.help", "Your choices are kept.", "Suas escolhas ficam salvas.", "Tus opciones se guardan.", "Le tue scelte restano salvate.", "Deine Auswahl bleibt gespeichert."),
};

var root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
var folder = Path.Combine(root, "src", "ElementalBombs", "Content", "Lang");
Directory.CreateDirectory(folder);

var seen = new HashSet<string>();
foreach (var entry in texts)
{
    if (!seen.Add(entry.Key))
    {
        throw new InvalidOperationException($"Duplicate key: {entry.Key}");
    }
}

// Keep accents readable in the files instead of \u00e9 escapes.
var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
for (var language = 0; language < codes.Length; language++)
{
    var table = new Dictionary<string, string>();
    foreach (var entry in texts)
    {
        table[entry.Key] = language switch
        {
            0 => entry.En,
            1 => entry.Pt,
            2 => entry.Es,
            3 => entry.It,
            _ => entry.De,
        };
    }

    var path = Path.Combine(folder, $"{codes[language]}.json");
    File.WriteAllText(path, JsonSerializer.Serialize(table, options) + "\n");
    Console.WriteLine($"{path}: {table.Count} texts");
}
