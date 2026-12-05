# Play listing drafts, 10 languages (2026-12-05)

Drafts only. Nothing here has been pasted into Play Console or sent for review. Michael pastes them (or says yes to
having them pasted) one language at a time; the listing then goes for review with whatever else is pending.

Built from `docs/growth/aso/keywords-2026-12-05.md`. Every language keeps the same promise: big readable cards,
offline, play money, the sweep pot, made for players 60+. Each one is written for its own readers and search habits,
not translated line by line. In-app terms (sweep pot, room names, Comeback Boost, How to play, Settings) use the exact
words from `Unity/Assets/Resources/Locales/<lang>.json`, so the listing and the game agree.

## Rules every draft follows

- **No claims the app does not back up.** No real money, no prizes, no "fair" or "random" deal claims, no "#1" or
  "best". Play money only; the 18+ social-casino disclaimer closes every description.
- **Comeback Boost is disclosed in every language** (it is on by default and can be switched off in Settings; wording
  follows the in-app `guideComebackBody`). This clears the listing half of blocker 1 in the promotion plan; the app
  half (Settings switch and How to play section) shipped on 2026-11-17.
- **Ads are stated** ("the game shows ads"); "nothing to buy" is true (there are no in-app purchases).
- **Language honesty:** the dealer's voice is English in every language (one English voice set), and some menus are
  still English, so the nine translated listings say so in one line, and the "Hear every hand" section appears only
  in en-US.
- **No price words in titles** (Play metadata policy: "free", "best", "#1", "no ads" are not allowed in the title).
  "Free" lives in short and full descriptions only.
- **Offline** is claimed because the Unity build plays without a connection (README: the game falls back to offline
  services). Before the listing goes for review, confirm one full hand in airplane mode on the Play build; the
  September 2026 Flutter-era listing explicitly avoided the claim.

## Character counts (Play limits: title 30, short 80, full 4000)

| Play code | Title text | Title chars | Short chars | Full chars |
|---|---|---|---|---|
| en-US | Blackjack 21 Big Cards Offline | 30 | 79 | 2826 |
| de-DE | Blackjack Offline Große Karten | 30 | 73 | 3077 |
| es-ES | Blackjack 21: Cartas Grandes | 28 | 76 | 2967 |
| fr-FR | Blackjack 21 : Grandes Cartes | 29 | 80 | 3200 |
| pt-BR | Blackjack 21 Cartas Grandes | 27 | 79 | 2944 |
| ru-RU | Блэкджек 21 очко: карты крупно | 30 | 73 | 2815 |
| ja-JP | ブラックジャック21：大きなカード・オフライン | 23 | 55 | 1389 |
| zh-CN | Blackjack 21点：大字纸牌 单机版 | 22 | 40 | 976 |
| iw-IL | בלאקג'ק 21: קלפים גדולים | 24 | 73 | 2277 |
| ar | بلاك جاك 21: أوراق كبيرة | 24 | 68 | 2419 |

Counts are Unicode characters (what Play counts), measured by script, not by hand. Play Console codes: Hebrew is
`iw-IL`; if the Console shows `es-419` instead of `es-ES`, the Spanish draft is written to fit either.

## en-US: English (United States), default listing

**Title** (30/30)

```
Blackjack 21 Big Cards Offline
```

**Short description** (79/80)

```
Offline blackjack 21 with big, easy-to-read cards. Beat 4 rivals and the dealer
```

**Full description** (2826/4000)

```
Offline blackjack 21 with big, easy-to-read cards and a twist: you play against four opponents and the dealer at a five-seat table, and the best hand sweeps every chip the losers left behind. No wifi needed, no real money.

BIG CARDS, EASY TO READ
Built for people who want to see the game, including players 60+. Large-print cards, a big balance, oversized chips and buttons, and a table that stays full size all the way through the hand. No squinting, no pinch-zoom. Blackjack you can actually read on a phone.

PLAY REAL BLACKJACK 21
Hit, stand, double down, split, surrender and insurance, with blackjack paying 3:2, the dealer standing on 17 and a six-deck shoe. Classic Vegas casino rules.

BEAT THE TABLE, NOT JUST THE DEALER
Four other players sit at the table with you. Beat the dealer to keep your bet, then beat the table to sweep the pot. Every hand is a race to 21 against five hands, not one. Want it quieter? The Trio Table seats two rivals, and Heads-Up is you against the dealer alone.

OFFLINE BLACKJACK, ANYWHERE
No internet, no mobile data, no problem. Play blackjack on a plane, on the train or with no wifi. Daily chips, a play-day streak bonus and a rebuy when you run low keep the game going.

LEARN BLACKJACK AS YOU PLAY
Your first three hands are coached one lesson at a time: how to play a hand, how to read the dealer's up-card, then the bigger moves and the sweep pot. A full "How to play" guide with card values, every move, dealer rules and payouts is always one tap away. A clear table and slow-paced dealing make it easy for beginners and quick for regulars.

HEAR EVERY HAND
The dealer calls its total as it plays, your hand total is read aloud when the turn reaches you, and every result is spoken. Turn the voice off any time and keep the sound effects.

COMEBACK BOOST, IN THE OPEN
After two losses in a row, or when your chips run low, the game may deal your first two cards as the best of three tries. It is on by default, explained in How to play, and one switch in Settings turns it off for a straight deal from the shuffled shoe.

PLAY WITH FRIENDS
Invite friends with one WhatsApp link, sit at the same table, and race them on hourly, daily and all-time leaderboards. Sign in with Google to keep your chips, friends and standings across devices, or play as a guest.

FREE TO PLAY
Free chips every day and nothing to buy. Play money only; the game shows ads.

Also called 21, twenty-one, black jack or pontoon, this is the classic casino card game with big cards and a full table: an easy-to-read card game for seniors and anyone who likes large print.

This game is intended for an adult audience and does not offer real money gambling or any opportunities to win real money or prizes. Practice or success at social casino gaming does not imply future success at real money gambling.
```

**Why these choices:** Title and short description unchanged from `play-assets/listing-en-US.json` (the version sent for review on
2026-12-05; the live page still showed the older short description "Free blackjack 21 card game with big,
easy-to-read cards. Play offline, no wifi" when checked today). Full-description changes, all small:
"large print" and "players 60+" and "card game for seniors" added (keywords nobody in blackjack owns);
"without glasses" replaced by the plan's promise "Blackjack you can actually read on a phone" (a claim we can stand
behind for everyone); "good blackjack trainer" dropped (strategy-trainer intent we do not serve, and Comeback Boost
skews the odds a trainer would teach); the Trio and Heads-Up rooms named; a **Comeback Boost disclosure**
paragraph added (wording follows the in-app `guideComebackBody`); "no purchases" now also says the game shows ads.

## de-DE: German

**Title** (30/30)

```
Blackjack Offline Große Karten
```

**Short description** (73/80)

```
Blackjack 21 ohne WLAN, mit großen Karten. Schlag den Dealer und 4 Gegner
```

**Full description** (3077/4000)

```
Blackjack 21 offline, mit großen, gut lesbaren Karten und einem Extra: Du spielst gegen vier Gegner und den Dealer an einem Tisch mit fünf Plätzen, und die beste Hand räumt alle Chips ab, die die Verlierer liegen lassen. Kein WLAN nötig, kein echtes Geld.

GROSSE KARTEN, KLAR ZU LESEN
Gemacht für alle, die das Spiel wirklich sehen wollen, auch für Spielerinnen und Spieler ab 60. Karten in Großdruck, ein gut sichtbarer Kontostand, große Chips und Tasten, und der Tisch bleibt die ganze Hand über in voller Größe. Kein Blinzeln, kein Zoomen. Blackjack, das man auf dem Handy wirklich lesen kann.

ECHTES BLACKJACK 21
Karte, Stehen, Verdoppeln, Teilen, Aufgeben und Versicherung. Blackjack zahlt 3:2, der Dealer steht ab 17, gespielt wird aus einem Schlitten mit sechs Decks. Klassische Casino-Regeln wie in Las Vegas.

SCHLAG DEN TISCH, NICHT NUR DEN DEALER
Vier weitere Spieler sitzen mit am Tisch. Schlag den Dealer, um deinen Einsatz zu behalten, und schlag den ganzen Tisch, um den Sweep-Pot abzuräumen. Jede Hand ist ein Rennen auf 21 gegen fünf Hände, nicht nur gegen eine. Lieber ruhiger? Am Trio-Tisch sitzen zwei Gegner, bei Heads-Up spielst du allein gegen den Dealer.

OFFLINE SPIELEN, ÜBERALL
Kein Internet, keine mobilen Daten, kein Problem: im Zug, im Flugzeug oder im Garten ohne WLAN. Tägliche Gratis-Chips, ein Bonus für jeden Spieltag in Folge und Nachschub, wenn die Chips knapp werden.

BLACKJACK LERNEN BEIM SPIELEN
Deine ersten drei Hände werden Schritt für Schritt begleitet: wie man eine Hand spielt, was die offene Karte des Dealers verrät, dann die größeren Züge und der Sweep-Pot. Die Spielanleitung mit Kartenwerten, allen Zügen, Dealer-Regeln und Auszahlungen ist immer nur einen Tipp entfernt. Ruhiges Austeilen macht den Einstieg leicht.

COMEBACK-BOOST, OFFEN ERKLÄRT
Nach zwei verlorenen Händen in Folge oder bei wenigen Chips kann das Spiel deine ersten zwei Karten als beste von drei Versuchen austeilen. Der Boost ist anfangs eingeschaltet, steht in der Spielanleitung und lässt sich in den Einstellungen abschalten. Dann wird ganz normal aus dem gemischten Schlitten ausgeteilt.

MIT FREUNDEN SPIELEN
Lade Freunde mit einem WhatsApp-Link ein, setzt euch an denselben Tisch und messt euch in stündlichen, täglichen und ewigen Bestenlisten. Melde dich mit Google an, um Chips und Freunde auf jedem Gerät zu behalten, oder spiel einfach als Gast.

KOSTENLOS
Jeden Tag Gratis-Chips und nichts zu kaufen. Nur Spielgeld; das Spiel zeigt Werbung.

Gut zu wissen: Tisch, Regeln und Anleitung sind auf Deutsch. Die Sprachansagen des Dealers und einige Menüs sind noch auf Englisch.

Blackjack, auch 21, Black Jack oder Siebzehn und Vier genannt: das klassische Casino-Kartenspiel mit großen Karten und vollem Tisch. Ein gut lesbares Kartenspiel für Senioren und alle, die es gern groß mögen.

Dieses Spiel richtet sich an Erwachsene. Es bietet kein Glücksspiel um echtes Geld und keine Möglichkeit, echtes Geld oder Preise zu gewinnen. Übung oder Erfolg bei Social-Casino-Spielen bedeutet keinen zukünftigen Erfolg beim Glücksspiel um echtes Geld.
```

**Why these choices:** Title change: today "Blackjack 21: Große Karten". "Blackjack offline" is a real German query where we already rank
about 9th from the description alone, and Germans say "Blackjack" or "17 und 4" far more than "21", so "Offline"
earns the title slot over "21" ("21" stays in the short description). If Michael prefers to keep "21" in the
title, the fallback is the current title unchanged. Terms match the app: Sweep-Pot, Trio-Tisch, Heads-Up,
Spielanleitung, Comeback-Boost, Einstellungen.

## es-ES: Spanish (works for es-419 too: neutral wording, no vosotros, no 'móvil'/'celular')

**Title** (28/30)

```
Blackjack 21: Cartas Grandes
```

**Short description** (76/80)

```
Blackjack 21 sin internet, con cartas grandes. Gana al crupier y a 4 rivales
```

**Full description** (2967/4000)

```
Blackjack 21 sin internet, con cartas grandes y fáciles de leer, y con un giro: juegas contra cuatro rivales y el crupier en una mesa de cinco puestos, y la mejor mano se lleva todas las fichas que dejan los perdedores. Sin wifi y sin dinero real.

CARTAS GRANDES, FÁCILES DE LEER
Pensado para quien quiere ver bien el juego, también para mayores de 60. Cartas con letra grande, saldo bien visible, fichas y botones grandes, y una mesa que no se encoge en toda la mano. Sin forzar la vista y sin hacer zoom. Un blackjack que de verdad se lee en el teléfono.

BLACKJACK 21 DE VERDAD
Pedir, plantarse, doblar, dividir, rendirse y seguro. El blackjack paga 3 a 2, el crupier se planta en 17 y se juega con un zapato de seis barajas. Reglas clásicas de los casinos de Las Vegas.

GANA A LA MESA, NO SOLO AL CRUPIER
Otros cuatro jugadores se sientan contigo. Gana al crupier para conservar tu apuesta y gana a la mesa para llevarte el bote de barrido. Cada mano es una carrera hacia el 21 contra cinco manos, no contra una. ¿Prefieres algo más tranquilo? En la Mesa Trío hay dos rivales y en Cara a cara juegas solo contra la banca.

JUEGA SIN CONEXIÓN, DONDE QUIERAS
Sin internet y sin datos: en el avión, en el tren o donde no llegue el wifi. Fichas gratis cada día, un bono por días seguidos de juego y una recarga cuando te quedas sin fichas.

APRENDE BLACKJACK JUGANDO
Tus tres primeras manos vienen guiadas, una lección cada vez: cómo jugar una mano, qué te dice la carta visible del crupier y, después, las jugadas grandes y el bote. La guía «Cómo jugar», con el valor de las cartas, cada jugada, las reglas del crupier y los pagos, está siempre a un toque. El reparto pausado se lo pone fácil a quien empieza.

IMPULSO DE REMONTADA, SIN SECRETOS
Tras dos manos perdidas seguidas, o cuando te quedan pocas fichas, el juego puede repartir tus dos primeras cartas como la mejor de tres tiradas. Viene activado, se explica en «Cómo jugar» y se apaga en Ajustes para recibir las cartas tal cual salen del zapato barajado.

JUEGA CON AMIGOS
Invita a tus amigos con un enlace de WhatsApp, juega en la misma mesa que ellos y compite en clasificaciones por hora, por día y de siempre. Entra con Google para guardar tus fichas y tus amigos en cualquier dispositivo, o juega como invitado.

GRATIS
Fichas gratis todos los días y nada que comprar. Solo fichas de juego; el juego muestra anuncios.

Para que lo sepas: la mesa, las reglas y la guía están en español. La voz del crupier y algunos menús siguen en inglés.

También llamado 21, veintiuno o black jack, es el clásico juego de cartas de casino, aquí con cartas grandes y la mesa llena: un juego de cartas fácil de leer para personas mayores y para quien prefiere la letra grande.

Este juego está dirigido a un público adulto y no ofrece apuestas con dinero real ni la posibilidad de ganar dinero o premios reales. La práctica o el éxito en juegos de casino social no implica éxito futuro en apuestas con dinero real.
```

**Why these choices:** Title unchanged. "Sin internet" moves into the short description: Spanish players type "blackjack sin internet"
(we rank about 18th from the description only). Terms match the app: bote de barrido, Mesa Trío, Cara a cara,
Impulso de remontada, Cómo jugar, Ajustes.

## fr-FR: French

**Title** (29/30)

```
Blackjack 21 : Grandes Cartes
```

**Short description** (80/80)

```
Blackjack 21 hors ligne, grandes cartes lisibles. Battez le croupier et 4 rivaux
```

**Full description** (3200/4000)

```
Blackjack 21 hors ligne, avec de grandes cartes faciles à lire et une particularité : vous jouez contre quatre adversaires et le croupier à une table de cinq places, et la meilleure main rafle tous les jetons laissés par les perdants. Pas besoin de wifi, pas d'argent réel.

DE GRANDES CARTES, FACILES À LIRE
Conçu pour ceux qui veulent bien voir le jeu, y compris les joueurs de plus de 60 ans. Des cartes en gros caractères, un solde bien visible, de grands jetons et de grands boutons, et une table qui garde sa taille du début à la fin de la main. Inutile de plisser les yeux ou de zoomer : un blackjack qu'on lit vraiment sur son téléphone.

LE VRAI BLACKJACK 21
Carte, rester, doubler, séparer, abandonner et assurance. Le blackjack paie 3 contre 2, le croupier s'arrête à 17 et l'on joue avec un sabot de six jeux. Les règles classiques des casinos de Las Vegas.

BATTEZ LA TABLE, PAS SEULEMENT LE CROUPIER
Quatre autres joueurs sont assis avec vous. Battez le croupier pour garder votre mise, puis battez la table pour rafler le pot de balayage. Chaque main est une course à 21 contre cinq mains, pas une seule. Envie de calme ? La Table Trio compte deux adversaires, et en Face à face vous jouez seul contre le croupier.

JOUEZ HORS LIGNE, PARTOUT
Ni internet ni données mobiles : jouez dans le train, en avion ou à la campagne sans wifi. Des jetons gratuits chaque jour, un bonus pour chaque jour de jeu d'affilée et une recharge quand vous êtes à court.

APPRENEZ LE BLACKJACK EN JOUANT
Vos trois premières mains sont guidées, une leçon à la fois : jouer une main, lire la carte visible du croupier, puis les grands coups et le pot. Le guide « Comment jouer » (valeur des cartes, chaque action, règles du croupier, gains) reste à portée de doigt. Une distribution posée rend le jeu facile à prendre en main.

LE COUP DE POUCE, EN TOUTE TRANSPARENCE
Après deux mains perdues d'affilée, ou quand il vous reste peu de jetons, le jeu peut vous servir vos deux premières cartes comme la meilleure de trois donnes. Le Coup de pouce est activé au départ, il est expliqué dans « Comment jouer » et se désactive dans les Paramètres pour une donne directe depuis le sabot mélangé.

JOUEZ ENTRE AMIS
Invitez vos amis par un simple lien WhatsApp, retrouvez-vous à la même table et affrontez-vous dans des classements horaires, quotidiens et de tous les temps. Connectez-vous avec Google pour garder vos jetons et vos amis sur tous vos appareils, ou jouez en invité.

GRATUIT
Des jetons gratuits tous les jours et rien à acheter. Jetons fictifs uniquement ; le jeu affiche des publicités.

Bon à savoir : la table, les règles et le guide sont en français. La voix du croupier et quelques menus sont encore en anglais.

Aussi appelé 21, vingt-et-un ou black jack, c'est le grand classique des jeux de cartes de casino, avec de grandes cartes et une table complète : un jeu de cartes lisible pour les seniors et pour tous ceux qui préfèrent les gros caractères.

Ce jeu est destiné à un public adulte et ne propose ni jeu d'argent réel ni possibilité de gagner de l'argent ou des prix réels. La pratique ou le succès dans les jeux de casino social ne présage pas d'un succès futur aux jeux d'argent réel.
```

**Why these choices:** Title wording unchanged; only French typography (a space before the colon). "Hors ligne" moves into the short
description: French search results for "blackjack hors ligne" show titles built on it ("Blackjack 21 Hors Ligne
Cartes") and we do not appear in the top 30 today. Terms match the app: pot de balayage, Table Trio, Face à face,
Coup de pouce, Comment jouer, Paramètres.

## pt-BR: Portuguese (Brazil)

**Title** (27/30)

```
Blackjack 21 Cartas Grandes
```

**Short description** (79/80)

```
Blackjack 21 offline com cartas grandes. Vença o dealer e 4 rivais, leve o pote
```

**Full description** (2944/4000)

```
Blackjack 21 offline com cartas grandes e fáceis de ler, e uma novidade: você joga contra quatro oponentes e o dealer numa mesa de cinco lugares, e a melhor mão leva todas as fichas que os perdedores deixaram na mesa. Não precisa de wi-fi e não tem dinheiro real.

CARTAS GRANDES, FÁCEIS DE LER
Feito para quem quer enxergar o jogo, inclusive quem tem mais de 60 anos. Cartas com letra grande, saldo bem visível, fichas e botões grandes, e uma mesa que não encolhe durante a mão. Sem forçar a vista, sem dar zoom. Um blackjack que dá para ler de verdade no celular.

BLACKJACK 21 DE VERDADE
Pedir carta, parar, dobrar, dividir, desistir e seguro. Blackjack paga 3 para 2, o dealer para no 17 e o jogo usa um sapato de seis baralhos. Regras clássicas dos cassinos de Las Vegas.

VENÇA A MESA, NÃO SÓ O DEALER
Mais quatro jogadores sentam com você. Vença o dealer para ficar com a sua aposta e vença a mesa para levar o pote da varredura. Cada mão é uma corrida até 21 contra cinco mãos, não só uma. Prefere algo mais calmo? Na Mesa Trio são dois rivais, e no Frente a frente é só você contra o dealer.

JOGUE OFFLINE, EM QUALQUER LUGAR
Sem internet, sem dados móveis: no ônibus, no avião ou onde o wi-fi não chega. Fichas grátis todo dia, bônus por dias seguidos de jogo e recarga quando as fichas acabam.

APRENDA BLACKJACK JOGANDO
As suas três primeiras mãos vêm com explicação, uma lição por vez: como jogar uma mão, o que a carta aberta do dealer indica e, depois, as jogadas maiores e o pote. O guia "Como jogar", com o valor das cartas, cada jogada, as regras do dealer e os pagamentos, fica sempre a um toque. As cartas saem sem pressa, então é fácil para quem está começando.

IMPULSO DE VIRADA, ÀS CLARAS
Depois de duas mãos perdidas seguidas, ou quando as suas fichas estão no fim, o jogo pode dar as suas duas primeiras cartas como a melhor de três tentativas. Ele vem ligado, está explicado em "Como jogar" e pode ser desligado em Configurações para receber as cartas direto do sapato embaralhado.

JOGUE COM OS AMIGOS
Convide amigos com um link de WhatsApp, sentem na mesma mesa e disputem rankings por hora, por dia e de todos os tempos. Entre com o Google para guardar suas fichas e seus amigos em qualquer aparelho, ou jogue como convidado.

GRÁTIS
Fichas grátis todos os dias e nada para comprar. Só fichas virtuais, sem dinheiro real; o jogo mostra anúncios.

Bom saber: a mesa, as regras e o guia estão em português. A voz do dealer e alguns menus ainda estão em inglês.

Também conhecido como 21, vinte e um ou black jack, é o clássico jogo de cartas de cassino, aqui com cartas grandes e mesa cheia: um jogo de cartas fácil de ler para a melhor idade e para quem gosta de letra grande.

Este jogo é destinado ao público adulto e não oferece apostas com dinheiro real nem chance de ganhar dinheiro ou prêmios reais. Praticar ou ter sucesso em jogos de cassino social não significa sucesso futuro em apostas com dinheiro real.
```

**Why these choices:** Title unchanged. The live pt-BR short description already leads with "offline" and we rank about 8th for
"21 cartas offline", so "offline" stays first; "fichas grátis, sem dinheiro real" moves to the description and the
sweep pot takes its place, matching en-US. Terms match the app: pote da varredura, Mesa Trio, Frente a frente,
Impulso de virada, Como jogar, Configurações.

## ru-RU: Russian

**Title** (30/30)

```
Блэкджек 21 очко: карты крупно
```

**Short description** (73/80)

```
Блэкджек 21 без интернета, крупные карты. Обыграйте дилера и 4 соперников
```

**Full description** (2815/4000)

```
Блэкджек 21 без интернета, с крупными, легко читаемыми картами и изюминкой: вы играете против четырёх соперников и дилера за столом на пять мест, и лучшая рука забирает все фишки, которые оставили проигравшие. Wi-Fi не нужен, реальных денег нет.

КРУПНЫЕ КАРТЫ, ВСЁ ВИДНО
Сделано для тех, кто хочет хорошо видеть игру, в том числе для игроков старше 60. Карты с крупными значками, заметный баланс, большие фишки и кнопки, а стол не уменьшается до конца раздачи. Не нужно щуриться и увеличивать экран. Блэкджек, который действительно удобно читать на телефоне.

НАСТОЯЩИЙ БЛЭКДЖЕК 21
Взять карту, остановиться, удвоить, разделить, сдаться и страховка. Блэкджек платит 3 к 2, дилер останавливается на 17, карты сдаются из шуза на шесть колод. Классические правила казино Лас-Вегаса.

ОБЫГРАЙТЕ СТОЛ, А НЕ ТОЛЬКО ДИЛЕРА
С вами за столом ещё четыре игрока. Обыграйте дилера, чтобы сохранить ставку, и обыграйте стол, чтобы забрать общий банк. Каждая раздача — гонка к 21 против пяти рук, а не одной. Хотите спокойнее? За столом «Трио» два соперника, а в режиме «Один на один» только вы и дилер.

ИГРАЙТЕ ОФЛАЙН, ГДЕ УГОДНО
Без интернета и мобильных данных: в поезде, в самолёте, на даче. Бесплатные фишки каждый день, бонус за дни игры подряд и пополнение, когда фишки заканчиваются.

УЧИТЕСЬ БЛЭКДЖЕКУ ПО ХОДУ ИГРЫ
Первые три раздачи идут с подсказками, по одному уроку: как сыграть руку, о чём говорит открытая карта дилера, затем крупные ходы и общий банк. Раздел «Как играть» с достоинством карт, всеми ходами, правилами дилера и выплатами всегда под рукой. Карты сдаются неспешно, поэтому новичкам легко.

БОНУС КАМБЭКА, БЕЗ СЕКРЕТОВ
После двух проигрышей подряд или когда фишек мало игра может сдать ваши первые две карты как лучшую из трёх попыток. Бонус включён по умолчанию, описан в разделе «Как играть» и отключается в настройках: тогда карты сдаются прямо из перемешанного шуза.

ИГРАЙТЕ С ДРУЗЬЯМИ
Пригласите друзей одной ссылкой в WhatsApp, садитесь за один стол и соревнуйтесь в почасовых, дневных и общих рейтингах. Войдите через Google, чтобы сохранить фишки и друзей на любом устройстве, или играйте как гость.

БЕСПЛАТНО
Бесплатные фишки каждый день, ничего не нужно покупать. Только игровые фишки; в игре есть реклама.

Полезно знать: стол, правила и обучение на русском языке. Голос дилера и некоторые меню пока на английском.

Блэкджек ещё называют 21, очко, двадцать одно или black jack. Это классическая карточная игра казино с крупными картами и полным столом: удобная карточная игра для пенсионеров и для всех, кому нравится крупный шрифт.

Игра предназначена для взрослой аудитории и не предлагает азартные игры на реальные деньги или возможность выиграть реальные деньги или призы. Практика или успех в социальных казино-играх не означают будущего успеха в азартных играх на реальные деньги.
```

**Why these choices:** Title change: today "Блэкджек 21: Крупные карты". "Очко" / "21 очко" is how Russians name the game (four of the
top results for "очко 21" carry it in the title; we sit about 29th). It fits only by shortening "крупные карты" to
"карты крупно". Fallback if Michael wants the old wording: keep the current title, "очко" stays in the description.
Terms match the app: общий банк, «Трио», «Один на один», Бонус камбэка, «Как играть».

## ja-JP: Japanese

**Title** (23/30)

```
ブラックジャック21：大きなカード・オフライン
```

**Short description** (55/80)

```
無料で遊べる、大きく見やすいカードのブラックジャック21。通信なしでもOK、4人のライバルとディーラーに勝負！
```

**Full description** (1389/4000)

```
大きく見やすいカードで遊ぶ、オフライン対応のブラックジャック21。ひとひねりあるルールが特徴です。5席のテーブルで4人の対戦相手とディーラーを相手に勝負し、テーブルでいちばん強い手が、負けたプレイヤーの残したチップをすべて総取りします。Wi-Fi不要、現金は一切使いません。

大きなカードで、ひと目でわかる
ゲームをしっかり見たい方のために作りました。60代以上の方にもおすすめです。大きな文字のカード、見やすい残高表示、大きなチップとボタン。ハンドの最後までテーブルは同じ大きさのままです。目を細めたり、画面を拡大したりする必要はありません。スマホで本当に読みやすいブラックジャックです。

本格ブラックジャック21
ヒット、スタンド、ダブルダウン、スプリット、サレンダー、インシュランスに対応。ブラックジャックの配当は3:2、ディーラーは17でスタンド、6デッキのシューを使用。ラスベガスの定番カジノルールです。

ディーラーだけでなく、テーブル全体に勝つ
テーブルにはあなたのほかに4人のプレイヤー。ディーラーに勝てばベットを守り、テーブル全員に勝てばスイープポットを獲得。毎回のハンドが、1人ではなく5つの手との21への競争です。落ち着いて遊びたいときは、ライバル2人のトリオテーブルや、ディーラーと1対1のヘッズアップもあります。

オフラインで、どこでも
インターネットもモバイルデータも不要。電車でも飛行機でも、Wi-Fiのない場所でも遊べます。毎日の無料チップ、連続プレイボーナス、チップが少なくなったときの補充で、ゲームを続けられます。

遊びながらブラックジャックを覚える
最初の3ハンドは、1回に1つずつ丁寧にガイドします。ハンドの進め方、ディーラーの表向きのカードの読み方、そして大きなアクションとスイープポットへ。カードの点数、すべてのアクション、ディーラーのルール、配当をまとめた「遊び方」はいつでもワンタップ。ゆっくりした配り方なので、初めての方も安心です。

カムバックブーストについて
2回続けて負けたときやチップが少ないときは、最初の2枚を3回の試行のうち最も良い組み合わせで配ることがあります。初期設定はオンで、「遊び方」に説明があり、「設定」でオフにすると、シャッフルしたシューからそのまま配られます。

友達と遊ぶ
WhatsAppのリンクひとつで友達を招待して同じテーブルに座り、1時間・1日・通算のランキングで競えます。Googleでログインすればチップや友達をどの端末でも引き継げます。ゲストのままでも遊べます。

無料で遊べる
毎日無料チップがもらえて、購入するものはありません。使うのはゲーム内チップのみで、広告が表示されます。

ご注意：テーブル、ルール、ガイドは日本語です。ディーラーの音声と一部のメニューは英語のままです。

21、トゥエンティワン、ブラックジャックとも呼ばれる定番のカジノ・トランプゲームを、大きなカードとにぎやかなテーブルで。シニアの方や、大きな文字が好きな方にぴったりのカードゲームです。

本ゲームは成人向けであり、現金を賭けるギャンブルや、現金・賞品を獲得する機会を提供するものではありません。ソーシャルカジノゲームでの練習や成功は、将来の現金ギャンブルでの成功を意味するものではありません。
```

**Why these choices:** Title change: today "ブラックジャック21：大きなカード" (17 of 30 characters used). "オフライン" fills the spare room:
Japanese results for "ブラックジャック オフライン" are mostly English-titled apps, and we are not in the top 30.
"無料" (free) goes in the short description, not the title (Play's metadata policy bars price words in titles).
Terms match the app: スイープポット, トリオテーブル, ヘッズアップ, カムバックブースト, 遊び方, 設定.

## zh-CN: Chinese (Simplified)

**Title** (22/30)

```
Blackjack 21点：大字纸牌 单机版
```

**Short description** (40/80)

```
免费的大牌大字二十一点纸牌游戏，单机离线也能玩。战胜荷官和4位对手，赢下横扫底池
```

**Full description** (976/4000)

```
一款离线也能玩的二十一点（Blackjack 21）纸牌游戏，牌面大、字也大，看得清清楚楚，还多了一个玩法：你在五个座位的牌桌上同时对战四位对手和荷官，桌上最好的一手牌可以横扫输家留下的全部筹码。无需 Wi-Fi，不涉及真钱。

大牌大字，一眼看清
为想把牌看清楚的玩家而做，也适合 60 岁以上的长辈。大字号牌面、醒目的余额、加大的筹码和按钮，整手牌过程中牌桌始终保持完整大小。不用眯眼，也不用放大屏幕。真正能在手机上看清的二十一点。

正宗二十一点规则
要牌、停牌、加倍、分牌、投降和保险一应俱全。Blackjack 赔付 3:2，庄家 17 点停牌，使用六副牌的牌靴。经典拉斯维加斯赌场规则。

不只赢庄家，还要赢全桌
牌桌上还有四位玩家和你同坐。赢过庄家就能保住下注，赢过全桌就能拿下横扫底池。每一手都是与五手牌一起冲向 21 点的比拼。想玩得轻松些？三人桌只有两位对手，单挑桌则是你和庄家一对一。

单机离线，随时随地
没有网络、不用流量也能玩：火车上、飞机上、没有 Wi-Fi 的地方都行。每天免费筹码、连续游戏奖励，筹码不够时还能补充。

边玩边学二十一点
前三手牌有分步指导，每次一课：怎么打一手牌、怎么看庄家的明牌，然后是进阶操作和横扫底池。“玩法说明”里有牌的点数、各种操作、庄家规则和赔付，随时一键打开。发牌节奏从容，新手也能轻松上手。

关于逆转加成
连输两手，或者筹码不多时，游戏可能会从三次尝试中挑出最好的一组作为你的前两张牌。此功能默认开启，在“玩法说明”中有解释，可以在“设置”里关闭，关闭后直接从洗好的牌靴中发牌。

和朋友一起玩
用一个 WhatsApp 链接邀请朋友，坐到同一张牌桌，在每小时、每日和总排行榜上一较高下。用 Google 登录可在不同设备上保留筹码和好友，也可以用游客身份直接玩。

免费畅玩
每天都有免费筹码，没有任何内购。只使用游戏筹码；游戏内有广告。

温馨提示：牌桌、规则和指导为中文；荷官语音和部分菜单仍为英文。

二十一点又叫 21 点、黑杰克（Black Jack），是最经典的赌场纸牌游戏。这里大牌大字、满座牌桌，适合中老年玩家和喜欢大字体的朋友。

本游戏面向成年人，不提供真钱赌博，也不提供赢取真钱或奖品的机会。在社交娱乐场游戏中的练习或成功，并不代表将来在真钱赌博中也会成功。
```

**Why these choices:** Title change: today "Blackjack 21: 大字纸牌". "21点" and "单机版" (the everyday word for an offline game) are
how Chinese players search; "二十一点" goes in the short description and body. Play is not available in mainland
China, so this listing mostly serves Singapore, Malaysia and the diaspora. Taiwan and Hong Kong read Traditional
Chinese and fall back to en-US today; a zh-TW listing would be an 11th language (not drafted here).
Terms match the app: 横扫底池, 三人桌, 单挑桌, 逆转加成, 玩法说明, 设置.

## iw-IL: Hebrew (Play's code is iw-IL)

**Title** (24/30)

```
בלאקג'ק 21: קלפים גדולים
```

**Short description** (73/80)

```
בלאקג'ק 21 בלי אינטרנט, עם קלפים גדולים וברורים. נצחו את הדילר ו-4 יריבים
```

**Full description** (2277/4000)

```
בלאקג'ק 21 בלי אינטרנט, עם קלפים גדולים וקלים לקריאה, ועם טוויסט: אתם משחקים מול ארבעה יריבים והדילר סביב שולחן של חמישה מושבים, והיד הטובה ביותר לוקחת את כל הצ'יפים שהמפסידים השאירו. בלי Wi-Fi ובלי כסף אמיתי.

קלפים גדולים, רואים הכול
בנוי למי שרוצה לראות את המשחק, כולל שחקנים בני 60 ומעלה. קלפים באותיות גדולות, יתרה בולטת, צ'יפים וכפתורים גדולים, ושולחן ששומר על הגודל המלא לאורך כל היד. בלי למצמץ ובלי להגדיל את המסך. בלאקג'ק שבאמת אפשר לקרוא בטלפון.

בלאקג'ק 21 אמיתי
קלף, עצירה, הכפלה, פיצול, כניעה וביטוח. בלאקג'ק משלם 3:2, הדילר עוצר על 17, ומחלקים משוּ של שש חפיסות. חוקי קזינו קלאסיים של לאס וגאס.

לנצח את השולחן, לא רק את הדילר
ארבעה שחקנים נוספים יושבים איתכם. נצחו את הדילר כדי לשמור על ההימור, ונצחו את השולחן כדי לקחת את קופת הסוויפ. כל יד היא מרוץ ל-21 מול חמש ידיים, לא מול אחת. מעדיפים בשקט? בשולחן שלישייה יש שני יריבים, וב"אחד על אחד" זה רק אתם והדילר.

משחקים אופליין, בכל מקום
בלי אינטרנט ובלי חבילת גלישה: ברכבת, בטיסה או בכל מקום בלי Wi-Fi. צ'יפים חינם כל יום, בונוס על ימי משחק ברצף ומילוי מחדש כשהצ'יפים נגמרים.

לומדים בלאקג'ק תוך כדי משחק
שלוש הידיים הראשונות מלוות בהדרכה, שיעור אחד בכל פעם: איך משחקים יד, מה אומר הקלף הגלוי של הדילר, ואחר כך המהלכים הגדולים וקופת הסוויפ. המדריך "איך משחקים", עם ערכי הקלפים, כל המהלכים, חוקי הדילר והתשלומים, תמיד במרחק נגיעה. החלוקה איטית ונינוחה, כך שקל להתחיל.

בוסט קאמבק, בגלוי
אחרי שתי ידיים מפסידות ברצף, או כשנשארו מעט צ'יפים, המשחק עשוי לחלק את שני הקלפים הראשונים שלכם כטובים מבין שלושה ניסיונות. הבוסט פועל כברירת מחדל, מוסבר ב"איך משחקים", ואפשר לכבות אותו בהגדרות ולקבל חלוקה ישרה מהשוּ המעורבב.

משחקים עם חברים
הזמינו חברים בקישור אחד בוואטסאפ, שבו יחד באותו שולחן והתחרו בטבלאות שיאים שעתיות, יומיות ושל כל הזמנים. התחברו עם Google כדי לשמור צ'יפים וחברים בכל מכשיר, או שחקו כאורחים.

חינם
צ'יפים חינם כל יום ואין מה לקנות. רק צ'יפים של משחק; במשחק מוצגות פרסומות.

כדאי לדעת: השולחן, החוקים וההדרכה בעברית. הקול של הדילר וחלק מהתפריטים עדיין באנגלית.

בלאקג'ק, או בלאק ג'ק, נקרא גם 21 או עשרים ואחת: משחק הקלפים הקלאסי של הקזינו, עם קלפים גדולים ושולחן מלא. משחק קלפים קריא ונוח לגיל הזהב ולכל מי שאוהב אותיות גדולות.

המשחק מיועד לקהל בוגר ואינו מציע הימורים בכסף אמיתי או אפשרות לזכות בכסף אמיתי או בפרסים. תרגול או הצלחה במשחקי קזינו חברתיים אינם מעידים על הצלחה עתידית בהימורים בכסף אמיתי.
```

**Why these choices:** Title unchanged: it already ranks about 2nd for "בלאקג'ק". The two-word spelling "בלאק ג'ק" (what the biggest
competitor uses, and where we are not in the top 30) is added to the body once. "בלי אינטרנט" goes in the short
description. Terms match the app: קופת הסוויפ, שולחן שלישייה, אחד על אחד, בוסט קאמבק, איך משחקים, הגדרות.

## ar: Arabic

**Title** (24/30)

```
بلاك جاك 21: أوراق كبيرة
```

**Short description** (68/80)

```
بلاك جاك 21 بدون إنترنت بأوراق كبيرة وواضحة. اهزم الموزّع و4 منافسين
```

**Full description** (2419/4000)

```
بلاك جاك 21 بدون إنترنت، بأوراق كبيرة وسهلة القراءة، ومع لمسة مختلفة: تلعب ضد أربعة منافسين والموزّع على طاولة من خمسة مقاعد، وأفضل يد تكسب كل الرقائق التي تركها الخاسرون. لا حاجة إلى واي فاي، ولا أموال حقيقية.

أوراق كبيرة وواضحة
صُممت لمن يريد أن يرى اللعبة بوضوح، ومنهم اللاعبون فوق الستين. أوراق بخط كبير، ورصيد ظاهر، ورقائق وأزرار كبيرة، وطاولة تبقى بحجمها الكامل حتى نهاية اليد. بلا إجهاد للعين وبلا تكبير للشاشة. بلاك جاك تستطيع قراءته فعلًا على الهاتف.

بلاك جاك 21 الحقيقي
سحب ورقة، والتوقف، والمضاعفة، والتقسيم، والاستسلام، والتأمين. البلاك جاك يدفع 3 مقابل 2، والموزّع يتوقف عند 17، والتوزيع من صندوق يضم ست مجموعات أوراق. قواعد كازينوهات لاس فيغاس الكلاسيكية.

اهزم الطاولة، لا الموزّع فقط
يجلس معك أربعة لاعبين آخرين. اهزم الموزّع لتحتفظ برهانك، واهزم الطاولة لتكسب وعاء الاكتساح. كل يد سباق نحو 21 أمام خمس أيدٍ لا يد واحدة. تفضّل الهدوء؟ في الطاولة الثلاثية منافسان فقط، وفي المواجهة المباشرة أنت والموزّع وحدكما.

العب بدون إنترنت في أي مكان
لا إنترنت ولا بيانات جوال: في القطار أو الطائرة أو في أي مكان بلا واي فاي. رقائق مجانية كل يوم، ومكافأة على أيام اللعب المتتالية، وإعادة تعبئة عندما تقل رقائقك.

تعلّم البلاك جاك أثناء اللعب
أول ثلاث أيدٍ مصحوبة بإرشاد خطوة بخطوة: كيف تلعب يدك، وماذا تعني ورقة الموزّع المكشوفة، ثم الحركات الكبيرة ووعاء الاكتساح. ودليل "كيفية اللعب" بقيم الأوراق وكل الحركات وقواعد الموزّع والمدفوعات متاح دائمًا بلمسة واحدة. التوزيع هادئ، فيسهل البدء على المبتدئين.

دعم العودة، بكل وضوح
بعد خسارة يدين متتاليتين، أو عندما تقل رقائقك، قد توزّع اللعبة أول ورقتين لك كأفضل نتيجة من ثلاث محاولات. هذه الميزة مفعّلة افتراضيًا، ومشروحة في "كيفية اللعب"، ويمكن إيقافها من الإعدادات لتوزيع الأوراق مباشرة من الصندوق المخلوط.

العب مع الأصدقاء
ادعُ أصدقاءك برابط واتساب واحد، واجلسوا على الطاولة نفسها، وتنافسوا في لوحات الصدارة كل ساعة وكل يوم وعلى الإطلاق. سجّل الدخول بحساب Google لتحتفظ برقائقك وأصدقائك على أي جهاز، أو العب كضيف.

مجانية
رقائق مجانية كل يوم ولا شيء للشراء. رقائق لعب فقط، وتعرض اللعبة إعلانات.

للعلم: الطاولة والقواعد والإرشاد باللغة العربية، أما صوت الموزّع وبعض القوائم فما زالت بالإنجليزية.

البلاك جاك، أو لعبة 21، من أشهر ألعاب الورق (الكوتشينة أو الشدة) في الكازينو، وهنا بأوراق كبيرة وطاولة كاملة: لعبة ورق سهلة القراءة لكبار السن ولكل من يحب الخط الكبير.

هذه اللعبة موجهة لجمهور بالغ، ولا تقدم مقامرة بأموال حقيقية ولا أي فرصة لربح أموال أو جوائز حقيقية. التدرّب أو النجاح في ألعاب الكازينو الاجتماعية لا يعني النجاح مستقبلًا في المقامرة بأموال حقيقية.
```

**Why these choices:** Title unchanged (we rank about 11-13th for "بلاك جاك" and "لعبة 21", ahead of us are mostly English titles).
"بدون إنترنت" goes in the short description; the regional words for playing cards (كوتشينة in Egypt, شدة in the
Levant) are added once. Simulated-casino apps are restricted in several Arab countries (Play content rating and
local law): check country availability before any Arabic-market push. Terms match the app: وعاء الاكتساح,
الطاولة الثلاثية, المواجهة المباشرة, دعم العودة, كيفية اللعب, الإعدادات.
