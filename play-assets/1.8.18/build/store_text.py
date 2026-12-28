"""Store copy for 1.8.18 in every Play language. Writes listings.json, release-notes.json and captions.json, and checks Play's limits.
Captions: bigcards, lobby, sweep, highhand, headsup, split, events, friends. Banner: two lines for the feature graphic."""
import json, pathlib
OUT = pathlib.Path(__file__).resolve().parent.parent
VIDEO = (OUT / 'video.txt').read_text().strip() if (OUT / 'video.txt').exists() else ''
T = {}

T['en-US'] = dict(
title='Blackjack 21 Big Cards Offline',
short='Offline blackjack with big, easy-to-read cards. Beat 4 rivals and take the pot',
full='''Play blackjack 21 offline with big cards you can read at a glance. Twelve tables, a talking dealer named Maya, and play chips only. The tables work without Wi-Fi.

BIG CARDS, CLEAR TOTALS
Your cards are the largest on the table. Your total sits right above them in gold, so there is nothing to add up. Maya reads the totals aloud, and you can mute her in Settings. If you enjoy large-print card games, pull up a chair.

BEAT THE DEALER, THEN THE TABLE
Hit, stand, double down, split, surrender or take insurance. Blackjack pays 3 to 2 and the dealer stands on 17. At shared tables, the bets other players lose go into a sweep pot. Beat Maya with the best hand at the table and you take the pot too.

FIND YOUR TABLE
• Bronze and Silver: you, four computer players and small bets
• Heads-Up: you against Maya, first to three wins
• High Hand: the highest hand takes every bet, even when the dealer busts
• Diamond Room and Penthouse: higher limits that open as you level up

NEW TO BLACKJACK?
Your first three hands are coached, one lesson at a time. After that, tap Hint when you are stuck, or practice up to three hands at once.

SOMETHING TO COME BACK FOR
Collect daily chips, finish missions, enter short events and play the daily five-hand challenge. Online, invite friends to a live duel or a tournament where everyone gets the same cards.

COMEBACK BOOST
This is on from the start. After two losses in a row, or when your chips run low, your opening hand may be stronger. Switch it off in Settings to play straight from the shuffled shoe.

Also called 21, twenty-one, black jack or pontoon.

For adults 18 and over. Contains ads. Virtual chips only. No real-money gambling, cash withdrawals or prizes of monetary value. Success in this game does not predict success at real-money gambling.''',
notes='There are twelve tables now; the bigger ones open as you level up. At High Hand, the highest hand takes every bet. Maya welcomes you by voice and explains each table. Ads no longer open on their own: only a banner and the videos you choose. Leave in the middle of a hand and it is played out for you; close the app and your bet comes back. New missions, levels and events, too.',
caps=[('Big cards.','Read every hand at a glance'),('Twelve tables.','From small bets to the Penthouse'),('Take the pot.','Best hand wins what the table lost'),('Highest hand takes all.','A new rule at the High Hand table'),('You against Maya.','First to three wins the duel'),('Split or double?','Every classic blackjack move'),('Short events.','A few hands, one goal'),('Play with friends.','Send one link and race for the top')],
banner=('BIG CARDS','Blackjack 21, offline'))
for k in ('en-GB','en-AU','en-IN'): T[k] = T['en-US']

T['iw-IL'] = dict(
title="בלאקג'ק 21: קלפים גדולים",
short="בלאקג'ק 21 בלי אינטרנט, עם קלפים גדולים וברורים. נצחו 4 יריבים וקחו את הקופה",
full='''בלאקג'ק 21 בלי אינטרנט, עם קלפים גדולים שרואים במבט אחד. שנים־עשר שולחנות, דילרית מדברת בשם מאיה וז'יטונים וירטואליים בלבד. השולחנות עובדים גם בלי Wi-Fi.

קלפים גדולים, סכום ברור
הקלפים שלכם הם הגדולים ביותר על השולחן. הסכום מופיע בזהב ממש מעליהם, כך שלא צריך לחשב. מאיה מקריאה את הסכומים באנגלית, ואפשר להשתיק אותה בהגדרות.

קודם הדילרית, אחר כך השולחן
משכו קלף, עצרו, הכפילו, פצלו, ותרו או קחו ביטוח. בלאקג'ק משלם 3 ל־2 והדילרית עוצרת ב־17. בשולחנות משותפים, ההימורים שהשחקנים האחרים הפסידו נכנסים לקופה. נצחו את מאיה עם היד הטובה בשולחן וקחו גם אותה.

בחרו שולחן
• Bronze ו־Silver: אתם, ארבעה שחקני מחשב והימורים קטנים
• Heads-Up: אתם מול מאיה, הראשון לשלושה ניצחונות
• High Hand: היד הגבוהה לוקחת את כל ההימורים, גם כשהדילרית נשרפת
• Diamond Room ו־Penthouse: הימורים גבוהים שנפתחים כשעולים רמה

חדשים בבלאקג'ק?
שלוש הידיים הראשונות מלוות בהדרכה, שיעור אחד בכל יד. אחר כך אפשר לבקש רמז, או לתרגל עד שלוש ידיים במקביל.

יש למה לחזור
אספו ז'יטונים יומיים, השלימו משימות, היכנסו לאירועים קצרים ושחקו באתגר היומי של חמש ידיים. עם חיבור לאינטרנט אפשר להזמין חברים לדו־קרב חי או לטורניר שבו כולם מקבלים אותם קלפים.

Comeback Boost
האפשרות מופעלת מההתחלה. אחרי שני הפסדים רצופים, או כשנשארים מעט ז'יטונים, יד הפתיחה עשויה להיות חזקה יותר. אפשר לכבות אותה בהגדרות ולשחק ישר מהחפיסה המעורבבת.

הממשק באנגלית ובשפות נוספות, ללא עברית.

לבני 18 ומעלה. כולל פרסומות. ז'יטונים וירטואליים בלבד. אין הימורים בכסף אמיתי, משיכות או פרסים בעלי ערך כספי. הצלחה במשחק אינה מעידה על הצלחה בהימורים בכסף אמיתי.''',
notes="עכשיו יש שנים־עשר שולחנות, והגדולים נפתחים כשעולים רמה. בשולחן High Hand היד הגבוהה לוקחת את כל ההימורים. מאיה מקבלת אתכם בקולה ומסבירה על כל שולחן. פרסומות כבר לא נפתחות מעצמן: רק באנר וסרטונים שבחרתם. עזבתם באמצע יד? היא משוחקת עד הסוף. סגרתם את האפליקציה? ההימור חוזר אליכם. נוספו גם משימות, רמות ואירועים.",
caps=[('קלפים גדולים.','רואים כל יד במבט אחד'),('שנים־עשר שולחנות.','מהימורים קטנים ועד ה־Penthouse'),('קחו את הקופה.','היד הטובה זוכה במה שהשולחן הפסיד'),('היד הגבוהה לוקחת הכול.','חוק חדש בשולחן High Hand'),('אתם מול מאיה.','הראשון לשלושה ניצחונות'),('לפצל או להכפיל?','כל המהלכים הקלאסיים'),('אירועים קצרים.','כמה ידיים, מטרה אחת'),('משחקים עם חברים.','שולחים קישור ומתחרים על הפסגה')],
banner=('קלפים גדולים',"בלאקג'ק 21, גם בלי אינטרנט"))

T['de-DE'] = dict(
title='Blackjack Offline Große Karten',
short='Blackjack 21 offline mit großen Karten. Schlag 4 Gegner und hol dir den Pot',
full='''Spiele Blackjack 21 offline, mit großen Karten, die du auf einen Blick erkennst. Zwölf Tische, eine sprechende Dealerin namens Maya und nur virtuelle Chips. Die Tische funktionieren ohne WLAN.

GROSSE KARTEN, KLARE PUNKTE
Deine Karten sind die größten am Tisch. Deine Punktzahl steht in Gold direkt darüber, du musst nichts zusammenrechnen. Maya sagt die Punkte auf Englisch an. In den Einstellungen schaltest du sie stumm.

ERST DIE DEALERIN, DANN DER TISCH
Karte, Stehen, Verdoppeln, Teilen, Aufgeben oder Versicherung. Blackjack zahlt 3 zu 2, die Dealerin steht ab 17. An Tischen mit Mitspielern wandern deren verlorene Einsätze in den Pot. Schlägst du Maya mit der besten Hand am Tisch, gehört er dir.

FINDE DEINEN TISCH
• Bronze und Silber: du, vier Computerspieler und kleine Einsätze
• Heads-Up: du gegen Maya, wer zuerst drei Siege hat
• Höchste Hand: Die höchste Hand nimmt alle Einsätze, auch wenn die Dealerin sich überkauft
• Diamantraum und Penthouse: höhere Limits, die mit deinem Level aufgehen

NEU BEIM BLACKJACK?
Deine ersten drei Hände werden begleitet, eine Lektion pro Hand. Danach hilft dir ein Tipp, wenn du unsicher bist. Oder du übst mit bis zu drei Händen gleichzeitig.

IMMER ETWAS ZU TUN
Hol dir tägliche Chips, erfülle Missionen, spiele kurze Events und die Tagesaufgabe über fünf Hände. Online forderst du Freunde live zum Duell oder zu einem Turnier heraus, bei dem alle dieselben Karten bekommen.

COMEBACK BOOST
Ist von Anfang an aktiv. Nach zwei Niederlagen in Folge oder bei wenigen Chips kann deine Starthand stärker ausfallen. In den Einstellungen schaltest du ihn aus und spielst direkt vom gemischten Stapel.

Ab 18 Jahren. Enthält Werbung. Nur virtuelle Chips. Kein Echtgeldspiel, keine Auszahlungen oder geldwerten Preise. Spielerfolge lassen keine Rückschlüsse auf den Erfolg beim Glücksspiel mit echtem Geld zu.''',
notes='Jetzt gibt es zwölf Tische, die großen öffnen sich mit deinem Level. Am Tisch „Höchste Hand“ nimmt die beste Hand alle Einsätze. Maya begrüßt dich mit ihrer Stimme und erklärt jeden Tisch. Werbung öffnet sich nicht mehr von selbst: nur ein Banner und Videos, die du auswählst. Verlässt du den Tisch mitten in der Hand, wird sie zu Ende gespielt. Schließt du die App, bekommst du den Einsatz zurück. Neu sind auch Missionen, Level und Events.',
caps=[('Große Karten.','Jede Hand auf einen Blick'),('Zwölf Tische.','Von kleinen Einsätzen bis zum Penthouse'),('Hol dir den Pot.','Die beste Hand gewinnt, was der Tisch verlor'),('Höchste Hand gewinnt alles.','Neue Regel am Tisch „Höchste Hand“'),('Du gegen Maya.','Wer zuerst drei Siege hat'),('Teilen oder verdoppeln?','Alle klassischen Blackjack-Züge'),('Kurze Events.','Ein paar Hände, ein Ziel'),('Spiel mit Freunden.','Ein Link, ein Rennen um Platz eins')],
banner=('GROSSE KARTEN','Blackjack 21, auch offline'))

T['es-ES'] = dict(
title='Blackjack 21: Cartas Grandes',
short='Blackjack 21 sin internet con cartas grandes. Gana a 4 rivales y llévate el bote',
full='''Juega al blackjack 21 sin conexión, con cartas grandes que se leen de un vistazo. Doce mesas, una crupier que habla llamada Maya y solo fichas virtuales. Las mesas funcionan sin wifi.

CARTAS GRANDES, TOTALES CLAROS
Tus cartas son las más grandes de la mesa. Tu total aparece justo encima, en dorado, así que no tienes que sumar nada. Maya canta los totales en inglés y puedes silenciarla en Ajustes.

PRIMERO LA CRUPIER, LUEGO LA MESA
Pide, plántate, dobla, divide, ríndete o toma el seguro. El blackjack paga 3 a 2 y la crupier se planta en 17. En las mesas compartidas, las apuestas que pierden los demás van al bote. Gana a Maya con la mejor mano de la mesa y también será tuyo.

ENCUENTRA TU MESA
• Bronce y Plata: tú, cuatro jugadores virtuales y apuestas pequeñas
• Cara a cara: tú contra Maya, gana quien llegue antes a tres
• Mano Alta: la mano más alta se lleva todas las apuestas, aunque la crupier se pase
• Sala Diamante y Ático: límites más altos que se abren al subir de nivel

¿NUEVO EN EL BLACKJACK?
Tus tres primeras manos vienen con ayuda, una lección cada vez. Después puedes pedir una pista cuando dudes o practicar con hasta tres manos a la vez.

SIEMPRE HAY ALGO QUE HACER
Recoge fichas diarias, completa misiones, entra en eventos cortos y juega el reto diario de cinco manos. Con conexión, invita a tus amigos a un duelo en directo o a un torneo en el que todos reciben las mismas cartas.

COMEBACK BOOST
Viene activado. Tras dos derrotas seguidas, o si te quedan pocas fichas, tu mano inicial puede ser más fuerte. Desactívalo en Ajustes para jugar directamente con el mazo barajado.

Solo para mayores de 18 años. Contiene anuncios. Fichas virtuales sin valor monetario. No hay apuestas con dinero real, retiradas ni premios de valor económico. Los resultados no predicen el éxito en juegos con dinero real.''',
notes='Ya hay doce mesas; las grandes se abren al subir de nivel. En Mano Alta, la mano más alta se lleva todas las apuestas. Maya te da la bienvenida con su voz y te explica cada mesa. Los anuncios ya no se abren solos: solo un banner y los vídeos que elijas. Si te vas en mitad de una mano, se juega hasta el final; si cierras la app, recuperas la apuesta. También hay misiones, niveles y eventos nuevos.',
caps=[('Cartas grandes.','Lee cada mano de un vistazo'),('Doce mesas.','De apuestas pequeñas hasta el Ático'),('Llévate el bote.','La mejor mano gana lo que perdió la mesa'),('La mano más alta gana todo.','Nueva regla en la mesa Mano Alta'),('Tú contra Maya.','Gana quien llegue antes a tres'),('¿Dividir o doblar?','Todas las jugadas clásicas'),('Eventos cortos.','Unas pocas manos y un objetivo'),('Juega con amigos.','Envía un enlace y compite por el primer puesto')],
banner=('CARTAS GRANDES','Blackjack 21, también sin internet'))
T['es-419'] = T['es-ES']

T['fr-FR'] = dict(
title='Blackjack 21 : Grandes Cartes',
short='Blackjack 21 hors ligne, grandes cartes. Battez 4 rivaux et raflez le pot',
full='''Jouez au blackjack 21 hors ligne avec de grandes cartes lisibles d’un coup d’œil. Douze tables, une croupière qui parle, Maya, et uniquement des jetons virtuels. Les tables fonctionnent sans Wi-Fi.

GRANDES CARTES, TOTAL CLAIR
Vos cartes sont les plus grandes de la table. Votre total s’affiche en doré juste au-dessus : rien à additionner. Maya annonce les totaux en anglais, et vous pouvez couper sa voix dans les réglages.

LA CROUPIÈRE D’ABORD, LA TABLE ENSUITE
Tirez, restez, doublez, séparez, abandonnez ou prenez l’assurance. Le blackjack paie 3 pour 2 et la croupière reste à 17. Aux tables partagées, les mises perdues par les autres vont dans le pot. Battez Maya avec la meilleure main de la table et il est à vous.

TROUVEZ VOTRE TABLE
• Bronze et Argent : vous, quatre joueurs virtuels et de petites mises
• Face à face : vous contre Maya, le premier à trois l’emporte
• Main Haute : la main la plus haute prend toutes les mises, même si la croupière saute
• Salon Diamant et Penthouse : des limites plus élevées, ouvertes à mesure que vous progressez

VOUS DÉBUTEZ ?
Vos trois premières mains sont accompagnées, une leçon à la fois. Ensuite, demandez un conseil en cas de doute ou entraînez-vous avec trois mains à la fois.

DE BONNES RAISONS DE REVENIR
Récupérez vos jetons du jour, terminez des missions, participez à de courts événements et relevez le défi quotidien en cinq mains. En ligne, invitez vos amis à un duel en direct ou à un tournoi où chacun reçoit les mêmes cartes.

COMEBACK BOOST
Il est activé dès le départ. Après deux défaites de suite, ou s’il vous reste peu de jetons, votre main de départ peut être plus forte. Désactivez-le dans les réglages pour jouer directement avec le paquet mélangé.

Réservé aux 18 ans et plus. Contient des publicités. Jetons virtuels uniquement. Aucun jeu d’argent réel, retrait ou gain de valeur monétaire. Les résultats ne préjugent pas de la réussite aux jeux d’argent réel.''',
notes='Douze tables désormais, les plus grandes s’ouvrent avec votre niveau. À Main Haute, la main la plus haute prend toutes les mises. Maya vous accueille de vive voix et présente chaque table. Les publicités ne s’ouvrent plus seules : une bannière et les vidéos que vous choisissez. Si vous quittez la table en pleine main, elle est jouée jusqu’au bout ; si vous fermez l’appli, la mise vous est rendue. Aussi : missions, niveaux et événements.',
caps=[('Grandes cartes.','Chaque main se lit d’un coup d’œil'),('Douze tables.','Des petites mises jusqu’au Penthouse'),('Raflez le pot.','La meilleure main gagne ce que la table a perdu'),('La plus haute rafle tout.','Nouvelle règle à la table Main Haute'),('Vous contre Maya.','Le premier à trois l’emporte'),('Séparer ou doubler ?','Tous les coups classiques'),('Événements courts.','Quelques mains, un objectif'),('Jouez entre amis.','Un lien suffit pour viser la première place')],
banner=('GRANDES CARTES','Blackjack 21, même hors ligne'))

T['pt-BR'] = dict(
title='Blackjack 21 Cartas Grandes',
short='Blackjack 21 offline com cartas grandes. Vença 4 rivais e leve o pote',
full='''Jogue blackjack 21 offline com cartas grandes que você lê de relance. São doze mesas, uma dealer que fala, a Maya, e apenas fichas virtuais. As mesas funcionam sem Wi-Fi.

CARTAS GRANDES, TOTAL CLARO
Suas cartas são as maiores da mesa. O total aparece logo acima, em dourado, e você não precisa somar nada. A Maya anuncia os totais em inglês, e a voz pode ser desligada nas configurações.

PRIMEIRO A DEALER, DEPOIS A MESA
Peça, pare, dobre, divida, desista ou faça o seguro. O blackjack paga 3 por 2 e a dealer para no 17. Nas mesas com outros jogadores, as apostas que eles perdem vão para o pote. Vença a Maya com a melhor mão da mesa e ele também é seu.

ENCONTRE SUA MESA
• Bronze e Prata: você, quatro jogadores virtuais e apostas pequenas
• Frente a frente: você contra a Maya, vence quem chegar a três primeiro
• Mão Alta: a mão mais alta leva todas as apostas, mesmo se a dealer estourar
• Sala Diamante e Cobertura: limites maiores que abrem conforme você sobe de nível

NOVO NO BLACKJACK?
Suas três primeiras mãos são guiadas, uma lição por vez. Depois, peça uma dica quando tiver dúvida ou pratique com até três mãos ao mesmo tempo.

SEMPRE HÁ O QUE FAZER
Pegue fichas diárias, complete missões, entre em eventos curtos e jogue o desafio diário de cinco mãos. Com internet, chame os amigos para um duelo ao vivo ou um torneio em que todos recebem as mesmas cartas.

COMEBACK BOOST
Já vem ativado. Depois de duas derrotas seguidas, ou com poucas fichas, sua mão inicial pode ser mais forte. Desative nas configurações para jogar direto do baralho embaralhado.

Para maiores de 18 anos. Contém anúncios. Apenas fichas virtuais. Sem apostas com dinheiro real, saques ou prêmios de valor monetário. O desempenho no jogo não indica sucesso em apostas com dinheiro real.''',
notes='Agora são doze mesas; as maiores abrem conforme você sobe de nível. Na Mão Alta, a mão mais alta leva todas as apostas. A Maya recebe você com a própria voz e explica cada mesa. Os anúncios não abrem mais sozinhos: só um banner e os vídeos que você escolher. Se você sair no meio da mão, ela é jogada até o fim; se fechar o app, a aposta volta. Também há missões, níveis e eventos.',
caps=[('Cartas grandes.','Leia cada mão de relance'),('Doze mesas.','De apostas pequenas até a Cobertura'),('Leve o pote.','A melhor mão ganha o que a mesa perdeu'),('A mão mais alta leva tudo.','Nova regra na mesa Mão Alta'),('Você contra a Maya.','Vence quem chegar a três primeiro'),('Dividir ou dobrar?','Todas as jogadas clássicas'),('Eventos curtos.','Poucas mãos, um objetivo'),('Jogue com amigos.','Envie um link e dispute o topo')],
banner=('CARTAS GRANDES','Blackjack 21, até sem internet'))

T['ru-RU'] = dict(
title='Блэкджек 21 очко: карты крупно',
short='Блэкджек 21 без интернета, крупные карты. Обыграйте 4 соперников и заберите банк',
full='''Играйте в блэкджек 21 без интернета крупными картами, которые видно с первого взгляда. Двенадцать столов, говорящий дилер Майя и только виртуальные фишки. Столы работают без Wi-Fi.

КРУПНЫЕ КАРТЫ, ПОНЯТНЫЙ СЧЁТ
Ваши карты самые большие на столе. Сумма очков горит золотом прямо над ними, считать ничего не нужно. Майя называет очки вслух по-английски, а голос можно выключить в настройках.

СНАЧАЛА ДИЛЕР, ПОТОМ ВЕСЬ СТОЛ
Берите карту, останавливайтесь, удваивайте, разделяйте, сдавайтесь или берите страховку. Блэкджек платит 3 к 2, дилер останавливается на 17. За общими столами проигранные ставки соперников идут в банк. Обыграйте Майю с лучшей рукой за столом, и банк тоже ваш.

ВЫБЕРИТЕ СТОЛ
• Бронзовый и Серебряный: вы, четыре компьютерных игрока и небольшие ставки
• Один на один: вы против Майи, до трёх побед
• Старшая рука: старшая рука забирает все ставки, даже если у дилера перебор
• Бриллиантовый зал и Пентхаус: высокие лимиты, которые открываются с уровнем

ВПЕРВЫЕ ИГРАЕТЕ?
Первые три раздачи проходят с подсказками, по одному уроку за раз. Потом можно взять подсказку в трудный момент или тренироваться сразу на трёх руках.

ЕСТЬ РАДИ ЧЕГО ВЕРНУТЬСЯ
Забирайте ежедневные фишки, выполняйте задания, участвуйте в коротких событиях и играйте ежедневное испытание из пяти раздач. По сети можно позвать друзей на дуэль или турнир, где всем приходят одинаковые карты.

COMEBACK BOOST
Включён с самого начала. После двух поражений подряд или при нехватке фишек начальная рука может быть сильнее. Отключите его в настройках, чтобы играть прямо из перемешанной колоды.

Для лиц от 18 лет. Есть реклама. Только виртуальные фишки. Нет ставок на реальные деньги, вывода средств и ценных призов. Успех в игре не гарантирует успеха в азартных играх на деньги.''',
notes='Теперь столов двенадцать, крупные открываются с уровнем. За столом «Старшая рука» лучшая рука забирает все ставки. Майя встречает вас голосом и рассказывает о каждом столе. Реклама больше не открывается сама: только баннер и видео по вашему выбору. Вышли посреди раздачи — она доигрывается, закрыли приложение — ставка возвращается. Ещё появились задания, уровни и события.',
caps=[('Крупные карты.','Любая рука видна с первого взгляда'),('Двенадцать столов.','От малых ставок до пентхауса'),('Заберите банк.','Лучшая рука берёт то, что проиграл стол'),('Старшая рука берёт всё.','Новое правило за столом «Старшая рука»'),('Вы против Майи.','Дуэль до трёх побед'),('Разделить или удвоить?','Все классические ходы'),('Короткие события.','Несколько раздач и одна цель'),('Играйте с друзьями.','Одна ссылка — и гонка за первое место')],
banner=('КРУПНЫЕ КАРТЫ','Блэкджек 21 без интернета'))

T['zh-CN'] = dict(
title='Blackjack 21点：大字纸牌 单机版',
short='单机离线二十一点，大号扑克牌一眼看清。战胜4位对手，赢下底池',
full='''离线畅玩二十一点，大号扑克牌一眼就能看清。十二张牌桌，会说话的荷官 Maya，只用虚拟筹码。没有 Wi-Fi 也能上桌。

大牌面，点数清楚
你的手牌是桌上最大的。金色点数就显示在牌的上方，不用自己加。Maya 会用英语报出点数，可在设置中静音。

先赢荷官，再赢全桌
要牌、停牌、加倍、分牌、投降或买保险。Blackjack 赔率 3 比 2，荷官 17 点停牌。在多人牌桌上，其他玩家输掉的下注会进入底池。用全桌最好的牌击败 Maya，底池也归你。

挑一张牌桌
• 铜桌和银桌：你和四位电脑玩家，小额下注
• 单挑桌：你对 Maya，先赢三局者胜
• 最大牌桌：点数最高的牌赢走所有下注，荷官爆牌也一样
• 钻石厅 和 顶层豪宅：随等级开放的高额牌桌

第一次玩？
前三手牌有教练带着打，每手学一点。之后拿不准时可以点提示，也可以同时练习最多三手牌。

每天都有新目标
领取每日筹码，完成任务，参加短时活动，挑战每日五手牌。联网后可以邀请好友实时对决，或参加人人拿到相同牌的锦标赛。

COMEBACK BOOST
默认开启。连输两局或筹码不足时，起手牌可能会更强。在设置中关闭后，直接从洗好的牌堆发牌。

仅限年满 18 岁的成年人。含广告。仅使用虚拟筹码，不涉及真钱赌博、提现或有现实价值的奖品。游戏成绩不能预测真钱赌博的结果。''',
notes='牌桌增至十二张，高额牌桌随等级开放。在最大牌桌，点数最高的牌赢走所有下注。Maya 会用语音欢迎你，并介绍每张牌桌。广告不再自动弹出，只有横幅和你主动选择的视频。中途离桌，系统会替你打完这手牌；关闭应用，下注会退还。还新增了任务、等级和活动。',
caps=[('大号扑克牌','每手牌一眼看清'),('十二张牌桌','从小额下注到顶层豪宅'),('赢下底池','最好的牌赢走全桌输掉的筹码'),('最高点数全拿','最大牌桌的新规则'),('你对 Maya','先赢三局者胜'),('分牌还是加倍？','经典玩法一应俱全'),('短时活动','几手牌，一个目标'),('和好友一起玩','发个链接，争夺榜首')],
banner=('大号扑克牌','二十一点，离线也能玩'))

T['ja-JP'] = dict(
title='ブラックジャック21：大きなカード・オフライン',
short='大きく見やすいカードのブラックジャック21。オフラインでもOK。4人のライバルに勝ってポットを獲得',
full='''ひと目で読める大きなカードで、ブラックジャック21をオフラインで遊べます。テーブルは12。声で話すディーラーのマヤがお相手し、使うのは仮想チップだけ。Wi-Fiがなくてもプレイできます。

大きなカード、見やすい合計
テーブルでいちばん大きいのは、あなたのカードです。合計はカードのすぐ上に金色で表示されるので、足し算はいりません。マヤが英語で合計を読み上げ、設定で消音できます。

まずディーラーに、次にテーブルに勝つ
ヒット、スタンド、ダブルダウン、スプリット、サレンダー、インシュランス。ブラックジャックの配当は3対2、ディーラーは17でスタンドします。ほかのプレイヤーがいるテーブルでは、負けた賭けがポットに入ります。いちばん強い手でマヤに勝てば、ポットもあなたのものです。

テーブルを選ぼう
• ブロンズとシルバー：コンピューター4人と少額ベット
• ヘッズアップ：マヤと1対1、先に3勝した方の勝ち
• ハイハンド：ディーラーがバーストしても、最高の手がすべての賭けを獲得
• ダイヤモンドルームとペントハウス：レベルが上がると開く高額テーブル

はじめての方へ
最初の3ハンドはコーチ付き。1回にひとつずつ覚えられます。その後は迷ったらヒントを使ったり、最大3ハンドを同時に練習したりできます。

毎日のお楽しみ
デイリーチップを受け取り、ミッションや短いイベント、5ハンドの日替わりチャレンジに挑戦。オンラインでは友達を招待して、リアルタイム対決や、全員に同じカードが配られる大会を楽しめます。

COMEBACK BOOST
最初からオンになっています。2連敗した後やチップが少ないとき、最初の手札が強くなることがあります。設定でオフにすると、シャッフルした山札からそのまま配られます。

18歳以上対象。広告を含みます。仮想チップのみを使用し、現金での賭け、換金、金銭的価値のある賞品はありません。ゲームの成績は現金を賭けるギャンブルでの成功を示すものではありません。''',
notes='テーブルが12に増え、高額テーブルはレベルが上がると開きます。ハイハンドでは、最高の手がすべての賭けを獲得します。マヤが声でお出迎えし、各テーブルを紹介します。広告が勝手に開くことはなくなり、バナーと自分で選んだ動画だけになりました。途中で席を離れてもハンドは最後まで進み、アプリを閉じた場合は賭けが戻ります。ミッション、レベル、イベントも追加しました。',
caps=[('大きなカード','どの手もひと目でわかる'),('12のテーブル','少額ベットからペントハウスまで'),('ポットを獲得','最高の手がテーブルの負け分を獲得'),('最高の手がすべて獲得','ハイハンドテーブルの新ルール'),('マヤと1対1','先に3勝した方の勝ち'),('スプリット？ダブル？','定番のアクションをすべて収録'),('短いイベント','数ハンドで目標に挑戦'),('友達と遊ぼう','リンクを送って首位を競おう')],
banner=('大きなカード','ブラックジャック21 オフライン対応'))

T['ar'] = dict(
title='بلاك جاك 21: أوراق كبيرة',
short='بلاك جاك 21 بدون إنترنت بأوراق كبيرة وواضحة. اهزم 4 منافسين واربح الوعاء',
full='''العب بلاك جاك 21 بدون إنترنت بأوراق كبيرة تقرؤها من النظرة الأولى. اثنتا عشرة طاولة، وموزّعة تتحدث إليك اسمها مايا، ورقائق افتراضية فقط. تعمل الطاولات دون Wi-Fi.

أوراق كبيرة ومجموع واضح
أوراقك هي الأكبر على الطاولة. يظهر مجموعك باللون الذهبي فوقها مباشرة، فلا حاجة إلى الحساب. تنطق مايا المجاميع بالإنجليزية، ويمكنك كتم صوتها من الإعدادات.

اهزم الموزّعة ثم الطاولة
اسحب أو توقف أو ضاعف أو قسّم أو انسحب أو خذ التأمين. يدفع البلاك جاك 3 إلى 2 وتتوقف الموزّعة عند 17. في الطاولات المشتركة تذهب رهانات الخاسرين إلى الوعاء. اهزم مايا بأفضل يد على الطاولة ليصبح الوعاء لك أيضًا.

اختر طاولتك
• البرونزية والفضية: أنت وأربعة لاعبين يديرهم الكمبيوتر ورهانات صغيرة
• مواجهة مباشرة: أنت ضد مايا، والفوز لمن يصل إلى ثلاثة أولًا
• اليد الأعلى: أعلى يد تأخذ كل الرهانات حتى لو تجاوزت الموزّعة 21
• غرفة الماس والبنتهاوس: حدود أعلى تُفتح كلما ارتفع مستواك

جديد على البلاك جاك؟
أول ثلاث جولات مع مدرّب، درس واحد في كل جولة. بعدها اطلب تلميحًا عند الحيرة أو تدرّب على ثلاث أيادٍ معًا.

ما يدعوك للعودة
اجمع رقائق يومية وأكمل المهام وشارك في فعاليات قصيرة وتحدي الجولات الخمس اليومي. ومع الاتصال بالإنترنت ادعُ أصدقاءك إلى مواجهة مباشرة أو بطولة يحصل فيها الجميع على الأوراق نفسها.

COMEBACK BOOST
مفعّل منذ البداية. بعد خسارتين متتاليتين أو عندما تقل رقائقك قد تكون يدك الأولى أقوى. أوقفه من الإعدادات لتلعب مباشرة من الأوراق المخلوطة.

للبالغين من عمر 18 عامًا فقط. يتضمن إعلانات. الرقائق افتراضية فقط، ولا توجد مراهنات بأموال حقيقية أو عمليات سحب أو جوائز ذات قيمة مالية. النجاح هنا لا يعني النجاح في المقامرة بأموال حقيقية.''',
notes='لدينا الآن اثنتا عشرة طاولة، وتُفتح الكبيرة منها كلما ارتفع مستواك. في طاولة اليد الأعلى تأخذ أعلى يد كل الرهانات. ترحب بك مايا بصوتها وتشرح كل طاولة. لم تعد الإعلانات تُفتح من تلقاء نفسها: شريط إعلاني فقط والفيديوهات التي تختارها. إذا غادرت أثناء الجولة تُستكمل حتى نهايتها، وإذا أغلقت التطبيق يعود رهانك. وأضفنا مهامًا ومستويات وفعاليات.',
caps=[('أوراق كبيرة','اقرأ كل يد من النظرة الأولى'),('اثنتا عشرة طاولة','من الرهانات الصغيرة إلى البنتهاوس'),('اربح الوعاء','أفضل يد تأخذ ما خسرته الطاولة'),('أعلى يد تأخذ كل شيء','قاعدة جديدة في طاولة اليد الأعلى'),('أنت ضد مايا','الفوز لمن يصل إلى ثلاثة أولًا'),('تقسيم أم مضاعفة؟','كل حركات البلاك جاك الكلاسيكية'),('فعاليات قصيرة','جولات قليلة وهدف واحد'),('العب مع أصدقائك','أرسل رابطًا وتنافسوا على الصدارة')],
banner=('أوراق كبيرة','بلاك جاك 21 بدون إنترنت'))

T['it-IT'] = dict(
title='Blackjack 21 Carte Grandi',
short='Blackjack 21 offline con carte grandi. Batti 4 avversari e prendi il piatto',
full='''Gioca a blackjack 21 offline con carte grandi che leggi a colpo d’occhio. Dodici tavoli, una croupier che parla di nome Maya e solo fiches virtuali. I tavoli funzionano senza Wi-Fi.

CARTE GRANDI, TOTALE CHIARO
Le tue carte sono le più grandi del tavolo. Il totale appare in oro proprio sopra, quindi non devi sommare nulla. Maya annuncia i totali in inglese e puoi silenziarla nelle impostazioni.

PRIMA LA CROUPIER, POI IL TAVOLO
Chiedi carta, stai, raddoppia, dividi, arrenditi o prendi l’assicurazione. Il blackjack paga 3 a 2 e la croupier sta a 17. Ai tavoli condivisi, le puntate perse dagli altri finiscono nel piatto. Batti Maya con la mano migliore del tavolo e il piatto è tuo.

TROVA IL TUO TAVOLO
• Bronze e Silver: tu, quattro giocatori virtuali e puntate basse
• Heads-Up: tu contro Maya, vince chi arriva prima a tre
• High Hand: la mano più alta prende tutte le puntate, anche se la croupier sballa
• Diamond Room e Penthouse: limiti più alti che si aprono salendo di livello

NUOVO AL BLACKJACK?
Le prime tre mani sono guidate, una lezione alla volta. Poi puoi chiedere un suggerimento o allenarti con tre mani insieme.

C’È SEMPRE QUALCOSA DA FARE
Ritira le fiches giornaliere, completa le missioni, partecipa a brevi eventi e gioca la sfida quotidiana di cinque mani. Online puoi invitare gli amici a un duello in diretta o a un torneo in cui tutti ricevono le stesse carte.

COMEBACK BOOST
È attivo dall’inizio. Dopo due sconfitte di fila, o con poche fiches, la mano iniziale può essere più forte. Disattivalo nelle impostazioni per giocare direttamente dal mazzo mescolato.

Interfaccia in inglese e altre lingue, italiano escluso. Dai 18 anni. Contiene annunci. Solo fiches virtuali. Nessuna scommessa in denaro reale, prelievo o premio di valore economico. I risultati non indicano il successo nel gioco d’azzardo con denaro reale.''',
notes='Ora i tavoli sono dodici; i più grandi si aprono salendo di livello. A High Hand la mano più alta prende tutte le puntate. Maya ti accoglie a voce e spiega ogni tavolo. Gli annunci non si aprono più da soli: solo un banner e i video che scegli tu. Se lasci il tavolo a metà mano, viene giocata fino in fondo; se chiudi l’app, riavrai la puntata. In più: missioni, livelli ed eventi.',
caps=[('Carte grandi.','Leggi ogni mano a colpo d’occhio'),('Dodici tavoli.','Da puntate basse fino al Penthouse'),('Prendi il piatto.','La mano migliore vince ciò che il tavolo ha perso'),('La mano più alta prende tutto.','Nuova regola al tavolo High Hand'),('Tu contro Maya.','Vince chi arriva prima a tre'),('Dividere o raddoppiare?','Tutte le mosse classiche'),('Eventi brevi.','Poche mani, un obiettivo'),('Gioca con gli amici.','Invia un link e punta al primo posto')],
banner=('CARTE GRANDI','Blackjack 21, anche offline'))

T['tr-TR'] = dict(
title='Blackjack 21 Büyük Kartlar',
short='Büyük kartlarla çevrimdışı Blackjack 21. 4 rakibi yen, ortadaki fişleri al',
full='''Bir bakışta okunan büyük kartlarla çevrimdışı Blackjack 21 oyna. On iki masa, Maya adında konuşan bir krupiye ve yalnızca sanal fişler. Masalar Wi-Fi olmadan da çalışır.

BÜYÜK KARTLAR, NET TOPLAM
Masadaki en büyük kartlar seninkiler. Toplamın hemen üzerlerinde altın renginde yazar, hesap yapman gerekmez. Maya toplamları İngilizce okur, sesini ayarlardan kapatabilirsin.

ÖNCE KRUPİYE, SONRA MASA
Kart çek, dur, ikiye katla, böl, pes et veya sigorta al. Blackjack 3’e 2 öder, krupiye 17’de durur. Ortak masalarda diğer oyuncuların kaybettiği bahisler ortada toplanır. Masanın en iyi eliyle Maya’yı yenersen onlar da senin olur.

MASANI SEÇ
• Bronze ve Silver: sen, dört bilgisayar oyuncusu ve küçük bahisler
• Heads-Up: Maya’ya karşı sen, üçe ilk ulaşan kazanır
• High Hand: krupiye batsa bile en yüksek el bütün bahisleri alır
• Diamond Room ve Penthouse: seviye atladıkça açılan yüksek limitler

BLACKJACK’E YENİ Mİ BAŞLIYORSUN?
İlk üç elin rehberli, her elde tek ders. Sonrasında takıldığında ipucu iste veya aynı anda üç ele kadar pratik yap.

GERİ DÖNMEK İÇİN NEDEN ÇOK
Günlük fişlerini al, görevleri tamamla, kısa etkinliklere katıl ve beş ellik günlük mücadeleyi oyna. İnternet varken arkadaşlarını canlı düelloya ya da herkese aynı kartların dağıtıldığı turnuvaya davet et.

COMEBACK BOOST
Başlangıçta açıktır. Üst üste iki yenilgiden sonra veya fişlerin azaldığında başlangıç elin daha güçlü olabilir. Doğrudan karıştırılmış desteden oynamak için ayarlardan kapat.

Arayüz İngilizce ve başka dillerde sunulur. Türkçe desteği yoktur. 18 yaş ve üzeri içindir. Reklam içerir. Yalnızca sanal fişler kullanılır. Gerçek parayla bahis, para çekme veya maddi değeri olan ödüller yoktur. Oyundaki başarı gerçek parayla oynanan oyunlarda başarı göstergesi değildir.''',
notes='Artık on iki masa var; büyükler seviye atladıkça açılır. High Hand masasında en yüksek el bütün bahisleri alır. Maya seni sesiyle karşılar ve her masayı anlatır. Reklamlar artık kendiliğinden açılmıyor: yalnızca banner ve senin seçtiğin videolar var. Elin ortasında kalkarsan el sonuna kadar oynanır; uygulamayı kapatırsan bahsin geri döner. Görevler, seviyeler ve etkinlikler de eklendi.',
caps=[('Büyük kartlar.','Her eli bir bakışta oku'),('On iki masa.','Küçük bahislerden Penthouse’a'),('Ortadakini al.','En iyi el, masanın kaybettiğini kazanır'),('En yüksek el hepsini alır.','High Hand masasında yeni kural'),('Maya’ya karşı sen.','Üçe ilk ulaşan kazanır'),('Bölmek mi, katlamak mı?','Klasik hamlelerin hepsi'),('Kısa etkinlikler.','Birkaç el, tek hedef'),('Arkadaşlarınla oyna.','Bir bağlantı gönder, zirve için yarış')],
banner=('BÜYÜK KARTLAR','Blackjack 21, internetsiz de'))

T['id'] = dict(
title='Blackjack 21 Kartu Besar',
short='Blackjack 21 offline dengan kartu besar. Kalahkan 4 lawan dan ambil potnya',
full='''Main blackjack 21 offline dengan kartu besar yang terbaca sekali lihat. Ada dua belas meja, bandar yang bisa bicara bernama Maya, dan hanya chip virtual. Semua meja bisa dimainkan tanpa Wi-Fi.

KARTU BESAR, TOTAL JELAS
Kartumu adalah yang terbesar di meja. Totalnya tampil berwarna emas tepat di atasnya, jadi kamu tidak perlu menghitung. Maya membacakan total dalam bahasa Inggris, dan suaranya bisa dimatikan di pengaturan.

KALAHKAN BANDAR, LALU SATU MEJA
Ambil kartu, berhenti, gandakan, pisah, menyerah, atau ambil asuransi. Blackjack membayar 3 banding 2 dan bandar berhenti di 17. Di meja bersama, taruhan yang hilang dari pemain lain masuk ke pot. Kalahkan Maya dengan kartu terbaik di meja dan pot itu juga milikmu.

PILIH MEJAMU
• Bronze dan Silver: kamu, empat pemain komputer, dan taruhan kecil
• Heads-Up: kamu melawan Maya, yang pertama meraih tiga kemenangan menang
• High Hand: nilai tertinggi mengambil semua taruhan, meski bandar melewati 21
• Diamond Room dan Penthouse: batas lebih tinggi yang terbuka seiring levelmu naik

BARU KENAL BLACKJACK?
Tiga ronde pertama dipandu, satu pelajaran setiap ronde. Setelah itu, minta petunjuk saat ragu atau berlatih hingga tiga tangan sekaligus.

SELALU ADA YANG BARU
Ambil chip harian, selesaikan misi, ikuti acara singkat, dan mainkan tantangan harian lima ronde. Saat online, ajak teman berduel langsung atau ikut turnamen dengan kartu yang sama untuk semua.

COMEBACK BOOST
Aktif sejak awal. Setelah dua kekalahan berturut-turut, atau saat chip menipis, kartu awalmu bisa lebih kuat. Matikan di pengaturan untuk bermain langsung dari tumpukan yang sudah dikocok.

Antarmuka tersedia dalam bahasa Inggris dan beberapa bahasa lain, belum termasuk bahasa Indonesia. Khusus usia 18 tahun ke atas. Berisi iklan. Hanya chip virtual. Tidak ada taruhan uang asli, penarikan uang, atau hadiah bernilai uang. Hasil permainan tidak memprediksi keberhasilan dalam perjudian uang asli.''',
notes='Kini ada dua belas meja; meja besar terbuka seiring levelmu naik. Di High Hand, nilai tertinggi mengambil semua taruhan. Maya menyambutmu dengan suaranya dan menjelaskan setiap meja. Iklan tidak lagi terbuka sendiri: hanya banner dan video yang kamu pilih. Jika kamu pergi di tengah ronde, ronde itu diselesaikan; jika aplikasi ditutup, taruhanmu kembali. Ada juga misi, level, dan acara.',
caps=[('Kartu besar.','Terbaca sekali lihat'),('Dua belas meja.','Dari taruhan kecil sampai Penthouse'),('Ambil potnya.','Kartu terbaik meraih yang hilang di meja'),('Nilai tertinggi ambil semua.','Aturan baru di meja High Hand'),('Kamu melawan Maya.','Tiga kemenangan lebih dulu'),('Pisah atau gandakan?','Semua langkah klasik blackjack'),('Acara singkat.','Beberapa ronde, satu target'),('Main bareng teman.','Kirim tautan dan rebut posisi puncak')],
banner=('KARTU BESAR','Blackjack 21, bisa offline'))

for k, t in T.items():
    n = (len(t['title']), len(t['short']), len(t['full']), len(t['notes']))
    print(k, *n)
    assert n[0] <= 30 and n[1] <= 80 and n[2] <= 4000 and n[3] <= 500 and len(t['caps']) == 8, k
def dump(name, d): (OUT / name).write_text(json.dumps(d, ensure_ascii=False, indent=2) + '\n')
dump('listings.json', {k: dict(title=t['title'], shortDescription=t['short'], fullDescription=t['full'], video=VIDEO) for k, t in T.items()})
dump('release-notes.json', {k: t['notes'] for k, t in T.items()})
dump('captions.json', {k: dict(caps=t['caps'], banner=t['banner']) for k, t in T.items()})
