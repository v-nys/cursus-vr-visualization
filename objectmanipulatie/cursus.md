---
title: "Objectmanipulatie met Godot XR Tools"
section_title: "Objectmanipulatie"
section_url: /objectmanipulatie/
---
# Objectmanipulatie met Godot XR Tools

Je neemt eerst een kubus vast en hangt daarna een bijl op een gereedschapsbord. Vervolgens gebruik je een bewegende snapzone voor een kogelmagazijn en onderzoek je hoe een tweede hand een slede (het deel van een pistool dat je naar achteren trekt) kan bedienen. De les gebruikt **Godot 4.5 en XR Tools 4.5.1**. De editorbeelden komen uit Olijs Godot XR Tools video's.

## Een kubus vastnemen

Maak een overgeërfde scène op basis van `addons/godot-xr-tools/objects/pickable.tscn`. Voeg een mesh voor de kubus toe en geef de bestaande collision node een passende boxvorm. Sla de scène op en plaats enkele instanties op de tafel. Voeg in de hoofdscène aan zowel de linker- als de rechtercontroller de pickupfunctie toe. Met de gripknop neem je een kubus vast. Bij deze eerste proef behoudt de kubus tijdens het grijpen zijn positie en oriëntatie ten opzichte van de hand zoals die waren op het moment van grijpen. [Deel 2, 1:21–3:48](https://www.youtube.com/watch?v=u66RwHdpeuQ&t=81s).

## HighlightVisible en de gele omtrek

Voeg met **Node toevoegen** een `HighlightVisible`-node toe onder de pickable. Geef die een eigen mesh als kind. De pickupfunctie duidt een voorwerp aan dat je kan grijpen. `HighlightVisible` toont op dat moment de extra mesh. Zo zie je vóór het indrukken van de gripknop welke kubus je zal vastnemen. De gewone mesh blijft de kubus zelf tekenen. [Deel 2, 3:51–4:37 en 6:05](https://www.youtube.com/watch?v=u66RwHdpeuQ&t=231s).

In deel 2 is de highlightmesh een iets grotere kubus met omgekeerde vlakken en een geel **Unshaded**-materiaal. In deel 3 kopieert Olij de mesh van de bijl naar de highlight en geeft hij die dezelfde positie als de originele mesh. Hij maakt de omtrek daar met drie materiaalinstellingen en slaat het materiaal op om het opnieuw te gebruiken. [Deel 3, 2:53–3:50](https://www.youtube.com/watch?v=UUwpEY_S9os&t=173s).

| Materiaalinstelling | Effect |
| --- | --- |
| **Unshaded** en geel | De gele kleur blijft zichtbaar zonder invloed van de verlichting. |
| **Cull Mode → Front** | Godot tekent de voorkanten van de highlightmesh niet. De gewone mesh bedekt het overlappende deel van de getekende achterkant. |
| **Grow → 0.002** | Het materiaal schuift de vertices langs hun normalen naar buiten. De vergrote achterkanten steken langs het silhouet uit en vormen de gele rand. |

De instellingen sturen de shader van het standaard 3D-materiaal aan. In de video stelt Olij die in via de Inspector. `HighlightVisible` regelt wanneer je het effect ziet, terwijl het materiaal bepaalt hoe de omtrek eruitziet.

![Gele omtrek rond de kubus in de Godot-editor](afbeeldingen/video-kubus-highlight.jpg)

*Deel 2, [4:35](https://www.youtube.com/watch?v=u66RwHdpeuQ&t=275s). De grotere highlightmesh tekent de gele omtrek van de kubus.*

## GrabPointHand en GrabPointSnap

Plaats onder de kubus een `GrabPointHand` voor de linkerhand en één voor de rechterhand. Zet de preview aan terwijl je de hand uitlijnt. Voor de linkerhand maakt Olij bij **Hand Pose** een `XRToolsHandPoseSettings`-resource en laadt hij **Grip Shaft** als gesloten pose. Schakel de preview kort uit en weer in om de nieuwe pose te zien. Verplaats en draai het grijppunt tot de hand goed om de kubus sluit. Herhaal dit voor rechts en verberg de previews voordat je test. De kubus springt bij het grijpen naar de ingestelde handpositie en -oriëntatie. [Deel 2, 4:39–6:12](https://www.youtube.com/watch?v=u66RwHdpeuQ&t=279s).

![Handpreview bij het uitlijnen van de kubus](afbeeldingen/video-kubus-hand.jpg)

*Deel 2, [5:55](https://www.youtube.com/watch?v=u66RwHdpeuQ&t=355s). Met de handpreview beoordeel je hoe de hand de kubus omsluit.*

In deel 3 krijgt de bijl naast de twee handgrijppunten een `GrabPointSnap`. Olij zet die node na de handgrijppunten in de scèneboom. De positie en rotatie van het snapgrijppunt bepalen welk punt van de bijl op de snapzone uitkomt en hoe de bijl daar georiënteerd wordt. [Deel 3, 2:37–2:52](https://www.youtube.com/watch?v=UUwpEY_S9os&t=157s) · [XR Tools Grab Points](https://godotvr.github.io/godot-xr-tools/docs/grab_point/).

> **Geheugensteuntje**  
> **De snapzone is waar het voorwerp terechtkomt. Het grabpoint bepaalt hoe het aansluit.** De zone zit op de bestemming, zoals het gereedschapsbord. Het grabpoint zit op het voorwerp, zoals de bijl. `GrabPointHand` lijnt het voorwerp uit met de hand, `GrabPointSnap` met de zone.

## SnapZones op het gereedschapsbord

Een `SnapZone` detecteert geschikte pickables in haar bereik, neemt er één over en houdt het op zijn plaats. Maak voor het bord een overgeërfde scène van `objects/snap_zone.tscn` en noem die `AxeSnapzone`. Plaats de bijl in de groep `Axe` en zet **Snap Require** van de snapzone op diezelfde groep. Plaats de zone als kind van het gereedschapsbord op de plek waar de bijl moet hangen. [Deel 3, 4:06–4:41 en 5:36–5:46](https://www.youtube.com/watch?v=UUwpEY_S9os&t=246s).

De video noemt laag **3** `objects` voor grijpbare voorwerpen en laag **17** `held object` voor voorwerpen die al worden vastgehouden. Een pickable wisselt van laag bij het opnemen of vastklikken. Het detectiemasker van de snapzone moet beide lagen kunnen zien. Olij benoemt ook laag **1** als `static world`, laag **2** als `dynamic world` en laag **20** als `player body`. [Deel 3, 0:25–1:10](https://www.youtube.com/watch?v=UUwpEY_S9os&t=25s) · [XR Tools Snap Zone](https://godotvr.github.io/godot-xr-tools/docs/snap_zone/).

### Dropped en snappen op afstand

| Snap Mode | Wanneer neemt de zone de bijl over? |
| --- | --- |
| **Dropped** | Je brengt de bijl binnen het bereik van de zone en laat haar daar los. |
| **Range** (op afstand) | Zodra de bijl binnen het bereik komt, kan de zone haar overnemen, ook terwijl je haar vasthoudt. |

**Range** is het label in de Inspector voor snappen op afstand. **Grab Distance** is de afstandsinstelling van de zone. Olij kiest voor het bord **Range**. In de proef hangt hij de bijl aan het bord, neemt hij haar er weer af en toont hij dat ze ook blijft hangen als hij haar naar het bord gooit. [Deel 3, 4:41–4:57 en 5:46–5:58](https://www.youtube.com/watch?v=UUwpEY_S9os&t=281s) · [XR Tools Snap Zone](https://godotvr.github.io/godot-xr-tools/docs/snap_zone/).

### HighlightRing

Voeg `HighlightRing` toe aan de snapzone om zichtbaar te maken waar een voorwerp kan vastklikken. Olij voegt aan het bord ook een afgeplatte, zwarte bijlmesh toe. Dat silhouet toont welk voorwerp op die plek hoort. De ring markeert de snapzone en de gele omtrek van `HighlightVisible` markeert het grijpbare voorwerp. [Deel 3, 4:58–5:36](https://www.youtube.com/watch?v=UUwpEY_S9os&t=298s).

![De ring en het zwarte bijlsilhouet in de snapzonescène](afbeeldingen/video-bijl-ring.jpg)

*Deel 3, [5:30](https://www.youtube.com/watch?v=UUwpEY_S9os&t=330s). De ring en het silhouet geven de plek op het bord aan.*

## Snapzones aan de PlayerBody

Olij maakt voor de virtuele holster een overgeërfde scène `BeltSnapZone`. Die krijgt een kleiner snapbereik en **Snap Require** staat op de groep `HandGun`. Een kleine, transparante bol maakt de zone zichtbaar. In de hoofdscène plaatst hij twee instanties als kinderen van `PlayerBody`, één aan elke kant. Hun positie is lokaal ten opzichte van de speler. Daardoor verplaatsen de zones en een voorwerp dat erin vastzit zich mee met de `PlayerBody`. [Deel 3, 7:28–8:22](https://www.youtube.com/watch?v=UUwpEY_S9os&t=448s).

![De bolvormige markeringen van de holsterzones tijdens de VR-proef](afbeeldingen/video-playerbody.jpg)

*Deel 3, [8:15](https://www.youtube.com/watch?v=UUwpEY_S9os&t=495s). De bollen maken de zones aan het spelerslichaam zichtbaar tijdens de proef.*

## Een snapzone verplaatsen tijdens een animatie

In de laatste demonstratie is het magazijn een afzonderlijke pickable uit hetzelfde virtuele model. Het krijgt handgrijppunten, een `GrabPointSnap` bovenaan en de groep `Magazine`. Olij gebruikt de magazijnmesh in het model als referentie om de snapzone uit te lijnen. Hij verschuift de zone met dezelfde offset als het snapgrijppunt op het losse magazijn. Daarna maakt hij de zone een kind van het virtuele model zelf en verbergt hij de referentiemesh. **Snap Require** laat alleen de groep `Magazine` toe. [Deel 3, 8:24–10:24 en 12:19–12:26](https://www.youtube.com/watch?v=UUwpEY_S9os&t=504s).

De `AnimationPlayer` animeert de **positie van de snapzone**. Een vastgeklikt magazijn volgt die positie vanzelf.

- **LoadMagazine** begint met de zone bij de opening. Zodra de zone het magazijn opneemt, start de animatie en schakelt ze de zone uit voor verdere interactie. De tweede positiesleutel brengt de zone naar binnen.
- **EjectMagazine** verplaatst de zone terug naar de opening. Een methodespoor roept `on_magazine_ejected` aan. Die methode gebruikt `drop_object()` op de zone en wist de bewaarde magazijnreferentie. Pas nadat het magazijn tijd heeft gehad om weg te vallen, schakelt een sleutel de zone weer in. Olij schuift die sleutel later in de tijd omdat de zone het uitgeworpen magazijn anders onmiddellijk terug opneemt. [Deel 3, 10:24–12:19, 12:54–13:00 en 13:56–14:15](https://www.youtube.com/watch?v=UUwpEY_S9os&t=624s).

![De snapzone bij de onderste positie, met de animatietijdlijn in beeld](afbeeldingen/video-snapzone-animatie.jpg)

*Deel 3, [11:00](https://www.youtube.com/watch?v=UUwpEY_S9os&t=660s). De onderste positie van de zone is een sleutel in `EjectMagazine`.*

### Signalen van de snapzone

| Signaal | Wanneer en waarvoor? |
| --- | --- |
| `has_picked_up(what)` | De zone heeft een voorwerp opgenomen en geeft het mee. Dit is het signaal dat Olij koppelt. De handler bewaart het magazijn en start `LoadMagazine`. |
| `has_dropped` | De zone heeft het voorwerp losgelaten. Het signaal heeft geen argument in de XR Tools-versie van de cursus. In de video wist Olij zijn magazijnreferentie in de uitwerpmethode nadat die `drop_object()` aanroept. |

De methodes op de animatiesporen horen bij de animatie. Het signaal `has_picked_up` komt van de snapzone en zet de laadanimatie in gang. [Deel 3, 12:26–13:00](https://www.youtube.com/watch?v=UUwpEY_S9os&t=746s).

In XR Tools 4.5.1 kan `drop_object()` een bezette zone ook vrijgeven terwijl **Enabled** uitstaat. Bij **Range** kan de zone het magazijn meteen opnieuw opnemen zodra je ze activeert terwijl het nog overlapt. De volgorde in het diagram gebruikt de gecorrigeerde timing uit de video. [XR Tools 4.5.1, snap_zone.gd](https://github.com/GodotVR/godot-xr-tools/blob/4.5.1/addons/godot-xr-tools/objects/snap_zone.gd).

```mermaid
flowchart TD
    A["MagazineSnapZone neemt magazijn over"] -->|"has_picked_up(what)"| B["Handler start LoadMagazine"]
    B --> C["Enabled uit · zone schuift naar binnen"]
    C -->|"verzoek om uitwerpen"| D["EjectMagazine schuift zone naar opening"]
    D -->|"methodespoor"| E["on_magazine_ejected → drop_object()"]
    E -->|"has_dropped · zonder argument"| F["Magazijn is vrij en valt weg"]
    F -->|"latere animatiesleutel"| G["Enabled aan"]
```

Hang [magazine_animation.gd](code/gdscript/magazine_animation.gd) of [MagazineAnimation.cs](code/csharp/MagazineAnimation.cs) aan de bestaande `AnimationPlayer` onder `Gun` en wijs `Pistol/MagazineSnapZone` toe in de Inspector. Met `Gun` als **Root Node** van de animaties wijzen de positiesporen naar `Pistol/MagazineSnapZone:position` en de discrete waardesporen naar `Pistol/MagazineSnapZone:enabled`. De laadanimatie schakelt de zone bij het begin uit. Het methodespoor van de uitwerpanimatie wijst naar `AnimationPlayer` en roept `on_magazine_ejected()` of `OnMagazineEjected()` aan.

Laat de knop die je voor uitwerpen kiest `request_eject()` of `RequestEject()` aanroepen. In de video leest Olij de knop van de controller die het model vasthoudt. De methode speelt de animatie alleen als er iets in de zone zit en de AnimationPlayer vrij is. Zo kan een tweede druk de tijdlijn niet onderbreken. [Godot 4.5, animatiesporen](https://docs.godotengine.org/en/4.5/tutorials/animation/animation_track_types.html).

**Probeer zelf.** Pauzeer de uitwerpanimatie net na het loslaten en kijk in de Remote Scene Tree of de zone nog uitgeschakeld is. Zet daarna de sleutel vroeger. Voorspel wat er bij **Range** gebeurt als het magazijn nog in het detectiegebied zit.

## De slede met de vrije hand bedienen

In deel 4 houdt één hand het virtuele model vast en bedient de andere hand de slede. Je hand kan opzij trekken of draaien. De slede moet toch langs de rail blijven. We verdelen die twee bewegingen over verschillende nodes. Je kan de oefening ook bouwen met een blok als model en een smaller blok als slede. [Deel 4, vanaf 4:30](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=270s) · [Afgewerkte tutorialscène](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/blob/d11951d/objects/part4/Gun.tscn).

Hier zie je de relevante takken uit de scène van Olij, met de nodetypes van Godot 4.5 en de naam `SlideOrigin` voor de `SlidePivot` uit de video. De twee niveaus `Pistol` komen uit de geïmporteerde modelscène. Klap in de editor beide niveaus open om de zichtbare `slide` te vinden. [Deel 4, 4:30–5:34](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=270s) · [Afgewerkte tutorialscène](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/blob/d11951d/objects/part4/Gun.tscn).

```text
Gun                         RigidBody3D met XRToolsPickable
├── CollisionShape3D
├── Pistol                  instantie van de modelscène
│   ├── Pistol              modelnode binnen de instantie
│   │   └── slide           zichtbare slede
│   │       ├── LoadedBullet     MeshInstance3D
│   │       ├── FiredBullet      MeshInstance3D
│   │       └── CasingSpawnPoint Marker3D
│   └── MagazineSnapZone    instantie van snap_zone.tscn
├── AnimationPlayer
└── SlideOrigin             Marker3D, SlidePivot in de video
    └── SlidePickup         instantie van pickable.tscn, zonder mesh
        ├── CollisionShape3D
        ├── GrabPointHandLeft
        └── GrabPointHandRight
```

Olij gebruikt de zichtbare slede eerst om het meetpunt uit te lijnen en sleept dat punt daarna rechtstreeks onder `Gun`. Plaats `SlideOrigin` midden op de greep in rust en zet de collider van `SlidePickup` rond die plek. Lijn de handgrijppunten daar uit. Zorg dat de lokale Z-as van `SlideOrigin` en die van de binnenste `Pistol` dezelfde richting hebben en dat beide meetruimtes dezelfde schaal hebben, bijvoorbeeld `(1, 1, 1)`. Dan komt een verplaatsing langs lokale Z bij het meetpunt overeen met dezelfde verplaatsing van `slide` in zijn parent. [Node3D en lokale transforms](https://docs.godotengine.org/en/4.5/classes/class_node3d.html).

| Node | Wat doet die tijdens het trekken? |
| --- | --- |
| `SlideOrigin` | Blijft op de rustplek van de greep ten opzichte van het hoofdmodel. Hij draait mee met het hoofdmodel en bepaalt de meetas. |
| `SlidePickup` | Volgt de vrije hand zolang die grijpt. Zijn onzichtbare collision shape geeft de pickupfunctie een doel. |
| `slide` | Verschuift alleen langs de rail. Zijn kinderen, waaronder de kamermeshes en de spawnmarker, bewegen mee. |

```mermaid
flowchart LR
    A["SlideOrigin · vast nulpunt"] --> B["Z van SlidePickup in de meetruimte"]
    H["Vrije hand · beweging in 3D"] -->|"XR Tools verplaatst"| P["SlidePickup · onzichtbare greep"]
    P -->|"wereldpositie"| B
    B -->|"begrens de afstand"| C["slide · beweging langs lokale −Z"]
```

**Waarom heeft de slede een vast meetpunt nodig?** Zodra je `slide` verschuift, zou de volgende handmeting vertrekken vanuit een ander nulpunt. De uitkomst hangt dan mee af van de verplaatsing die je net hebt toegepast. Aan `SlideOrigin` blijft de nulstand gekoppeld aan het hoofdmodel. `SlidePickup` levert de vrije beweging van de hand en `slide` toont alleen het bruikbare deel daarvan. [Eén as, begrenzing en drempels](../concepten/een-as-en-drempels.md).

### De grijpbare hulpnode instellen

Olij zet de oude **RigidBody Mode** van de grijpbare slide op **Static**. Gebruik op `SlidePickup` in Godot 4.5 **Freeze = On**, **Freeze Mode = Static** en in XR Tools **Release Mode = Frozen**. De node blijft een `RigidBody3D` met het addon-script. Zonder de bevriezing kan de hulpnode na het loslaten door zwaartekracht of meegegeven werpsnelheid bewegen. De static freeze-modus laat de pose door code wijzigen zonder botsingen langs het afgelegde pad te berekenen. Dat past bij een meetpunt dat XR Tools tijdens het vasthouden positioneert en dat wij bij loslaten direct terugzetten. Laat **Second Hand Grab** op **Ignore** op beide pickables. Elke hand heeft zo één eigen greep. Houd **Press To Hold** aan zodat het openzetten van de hand de greep vrijgeeft. Zet **Ranged Grab Method** op **None** op de hulpnode, zodat ze ook bij aangepaste handmaskers alleen dichtbij kan worden gegrepen. [Godot 4.5, RigidBody3D.freeze en FreezeMode](https://docs.godotengine.org/en/4.5/classes/class_rigidbody3d.html) · [XR Tools 4.5.1, pickable.gd](https://github.com/GodotVR/godot-xr-tools/blob/4.5.1/addons/godot-xr-tools/objects/pickable.gd).

| Instelling | Waarde in de les | Waarom? |
| --- | --- | --- |
| `SlidePickup` → **Collision Layer** in de Inspector | 19, **Grab Handles** | De nabijheidszone van de hand kan de greep vinden. Het script bewaart de laag en zet ze alleen terug wanneer een controller het model vastheeft. |
| `SlidePickup` → **Collision Mask** | Geen lagen | Het meetpunt hoeft zelf geen botsingen te zoeken met de wereld of de rest van het model. Laat ook andere bodies laag 19 uit hun eigen botsingsmasker houden. |
| `SlidePickup` → **Picked Up Layer** | Geen lagen | Zodra de vrije hand de greep overneemt, verdwijnt hij uit het detectiemasker van andere grabbers en snapzones. XR Tools herstelt de oorspronkelijke laag bij vrijgave. |
| Beide controllers → **Grab Collision Mask** | 3 en 19 | De nabijheidsdetectie moet zowel gewone pickables als de hulpnode zien. |
| Beide controllers → **Ranged Collision Mask** | 3, zonder 19 | Je bedient de slede met je hand vlak bij het model. Een greep op afstand zou ook van ver naast de rail kunnen vertrekken. |

Olij probeert eerst laag **3**. Daardoor kan de PlayerBody de hulpnode als botsingspartner zien, ook met een leeg masker op de hulpnode zelf. Bovendien ziet hij pas na het verbreden van de Inspector dat er nog hogere bits aanstaan. Hij wist die bits, ook bij **Picked Up Layer**, schakelt over naar laag **11** en voegt die toe aan de nabijheidsmaskers van beide handen. De les gebruikt de overeenkomstige standaardlaag **19** van XR Tools 4.5.1. Een hand zoekt met haar eigen masker naar de laag van het doel. Daarom kan ze `SlidePickup` zien terwijl het masker van die node leeg is. **Enabled = false** weigert een greep. **Collision Layer = 0** haalt de hulpnode ook uit de overlapdetectie zolang het model los is of in een snapzone zit. Gebruik de groep `HandGun` alleen voor het hoofdmodel en laat de groep `Magazine` op de magazijnroot staan. De zone gebruikt die groep pas nadat ze een voorwerp via haar masker gevonden heeft. [Deel 4, 12:09–12:19 en 13:21–14:31](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=801s) · [Lagen, maskers en groepen](../concepten/lagen-maskers-en-groepen.md) · [XR Tools 4.5.1, function_pickup.gd](https://github.com/GodotVR/godot-xr-tools/blob/4.5.1/addons/godot-xr-tools/functions/function_pickup.gd).

### Meten, vrijgeven en terugzetten

Het script zet de wereldpositie van `SlidePickup` om met `SlideOrigin.to_local()` of `ToLocal()`. Trek de huidige lokale Z af van de rust-Z, omdat in deze opstelling lokale **−Z** naar achteren wijst. Begrens de afstand onderaan op nul. Zolang de afstand kleiner is dan de maximale slag, verschuift het script de zichtbare slede. Bij het eindpunt roept het script één keer `_eject_and_load()` of `EjectAndLoad()` aan en vraagt het de addon om de greep los te laten. Daardoor kan een hand die bij het eindpunt blijft hangen de voorraad niet iedere physicsstap opnieuw aanspreken. [Godot 4.5, Node3D.to_local](https://docs.godotengine.org/en/4.5/classes/class_node3d.html#class-node3d-method-to-local).

```gdscript
var local_position := slide_origin.to_local(slide_pickup.global_position)
var pull := maxf(0.0, pickup_rest.origin.z - local_position.z)
if pull < travel:
    slide.position = slide_rest - Vector3(0.0, 0.0, pull)
```

```csharp
Vector3 localPosition = SlideOrigin.ToLocal(SlidePickup.GlobalPosition);
float pull = Mathf.Max(0.0f, _pickupRest.Origin.Z - localPosition.Z);
if (pull < Travel)
    SlideVisual.Position = _slideRest - new Vector3(0, 0, pull);
```

```mermaid
flowchart TD
    A["Hand pakt model vast"] -->|"Gun.picked_up(pickable)"| B["Maak SlidePickup grijpbaar"]
    B --> C["Andere hand grijpt SlidePickup"]
    C -->|"_physics_process / _PhysicsProcess"| D["Meet via SlideOrigin · verplaats slide langs rail"]
    D -->|"eindpunt bereikt"| E["Verwerk de kamerinhoud"]
    E --> F["SlidePickup.drop()"]
    C -->|"vrije hand opent"| G["SlidePickup.dropped(pickable)"]
    H["Hoofdhand opent"] -->|"Gun.dropped(pickable)"| I["Roep SlidePickup.drop() aan"]
    I -->|"na vrijgave"| J["Enabled uit · laag 0"]
    I -->|"als de greep bezet was"| G
    F --> G
    G --> K["Zet slide en SlidePickup terug in rustpose"]
```

**Wat doet `on_Gun_dropped` als je nog aan de slede trekt?** De controller die het hoofdmodel vastheeft kan links of rechts zijn. Als die hand opent, moet de andere hand ook haar greep verliezen. `drop()` vraagt de huidige grabber om vrij te geven en die vrijgave laat `SlidePickup.dropped(pickable)` afgaan. De handler zet zowel het zichtbare onderdeel als de hulpnode terug. Pas daarna schakelt de hoofdhandler de hulpnode uit en haalt ze uit de detectielaag. XR Tools herstelt tijdens het loslaten immers zelf de oude laag. Bij een al vrije greep doet `drop()` niets. Bij een greep die je vroegtijdig loslaat, loopt dezelfde reset zonder dat de kamer een cyclus uitvoert. [XR Tools 4.5.1, pickable.gd](https://github.com/GodotVR/godot-xr-tools/blob/4.5.1/addons/godot-xr-tools/objects/pickable.gd).

Olij gebruikt aanvankelijk twee mintekens bij het verplaatsen van de zichtbare slede. Hij corrigeert dat later in de video. Eén minteken zet de gemeten beweging om in een positieve afstand. Bij die afstand ga je vervolgens vanaf de rustpositie in de richting van lokale −Z. Hij verplaatst ook het terugzetten naar de handler voor `SlidePickup.dropped`. Daardoor keert de slede ook terug als je halverwege loslaat. Bij het loslaten van het hoofdmodel voegt hij laag 0 toe, omdat alleen `enabled` uitschakelen de physicslaag niet wist. De eindcode geeft de wereldpositie mee. In Godot 4 gebruiken we `to_local(wereldpositie)` om een positie om te zetten naar local space. [Deel 4, 12:19–13:15](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=739s) · [Afgewerkt Gun.gd](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/blob/d11951d/objects/part4/Gun.gd).

**Probeer zelf.** Draai het hele model een kwartslag. Trek eerst opzij en dan recht langs de rail. De hulpnode mag de vrije hand volgen. De zichtbare slede moet langs dezelfde lokale rail blijven bewegen. Laat vervolgens de hoofdhand los terwijl je halfweg bent. Kijk of de hulpnode meteen uit de hand en uit de detectielaag verdwijnt.

## De kamer tonen en de oude inhoud uitwerpen

Het magazijn bewaart een voorraad. De kamer bewaart één toestand. Een volle voorraad en een lege kamer kunnen dus tegelijk voorkomen. Bij een volledige sledeslag verwerken we eerst de vorige kamerinhoud. Pas daarna vragen we één item aan het magazijn dat op dat moment in de snapzone zit. Zo blijft de kamertoestand bestaan als je het magazijn wegneemt. [Deel 4, vanaf 2:20 en 9:00](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=140s) · [Toestanden en voorraad](../concepten/toestanden-en-voorraad.md).

![De editor toont de plaats van de kamerinhoud in het model](afbeeldingen/video-4-kamer.png)

*De editor toont de plaats van de kamerinhoud. De gizmo helpt de kamermesh uitlijnen met het model.*

![LoadedBullet en FiredBullet staan als zusters onder slide](afbeeldingen/video-4-scene-tree.png)

*Beide meshes hangen onder de zichtbare slide, zodat ze automatisch meeschuiven.*

| Naam | Rol |
| --- | --- |
| `LoadedBullet` | Mesh in het model. Alleen zichtbaar in toestand **geladen**. |
| `FiredBullet` | Mesh van de lege huls die nog in het model zit. Alleen zichtbaar in toestand **huls**. |
| `CasingSpawnPoint` | Marker onder `slide`. Geeft de beginpositie en oriëntatie aan de losse instantie. |
| `Casing.tscn` | Afzonderlijke scène met een vrij bewegende `RigidBody3D`, één botsingsvorm en twee alternatieve meshes. |
| `Casing.tscn/Bullet` en `Casing.tscn/Casing` | Twee `MeshInstance3D`-kinderen van die body. De oude kamertoestand bepaalt welke zichtbaar wordt. |

**Waarom is `CasingSpawnPoint` nodig als `FiredBullet` al bestaat?** De mesh zit waar de huls zichtbaar moet zijn *in* de kamer. De marker zit waar een body vrij mag beginnen bewegen. Plaats hem buiten de botsingsvorm van het hoofdmodel en geef de losse vorm voldoende ruimte. Draai de marker in de lokale weergave van de editor om zijn groene **+Y**-as in de uitwerprichting te zetten. De code leest die as uit de **globale** basis, zodat de richting meedraait met het model. De lokale weergavestand helpt je de as zien. De transform van de marker bepaalt de richting. Dezelfde marker dient voor een volle patroon en voor een huls, afhankelijk van de vorige toestand. [Deel 4, 9:05–9:33](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=545s) · [Afgewerkt Gun.gd](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/blob/d11951d/objects/part4/Gun.gd).

```text
Gun/Pistol/Pistol/slide
├── LoadedBullet       geladen  ─┐
├── FiredBullet        huls     ─┴─ één mesh zichtbaar volgens kamertoestand
└── CasingSpawnPoint   wereldpose en richting doorgeven
                │
                ▼
Wereld/Casing          nieuwe RigidBody3D per uitworp
├── Bullet             zichtbaar als de oude toestand geladen was
├── Casing             zichtbaar als de oude toestand huls was
├── CollisionShape3D   één vorm voor de vrije body
└── LifetimeTimer      timeout → queue_free()
```

![Losse Casing-scène met twee meshes, een botsingsvorm en een timer](afbeeldingen/video-4-casing.png)

*`Casing` is de naam van zowel de afzonderlijke scène-root als van een van de twee meshes.*

Maak `Casing.tscn` met de namen uit het diagram. Laat zwaartekracht aan zodat de instantie kan vallen. Voor deze oefening krijgt haar **Collision Layer** geen vinkjes en bevat haar **Collision Mask** alleen laag **1** voor de vaste wereld. Zo kan de huls landen zonder een extra doel te worden voor handen, houders of andere bewegende voorwerpen. Geef `LifetimeTimer` **Autostart** en **One Shot**, met **Wait Time = 2.0**. De code verbindt `timeout` met `queue_free()` zodat opeenvolgende proeven geen oude bodies opstapelen. Plaats `Gun` in je hoofdscène met de XR-rig en de vloer. In de voorbeeldcode is die hoofdscène `current_scene`. Voeg de losse instantie eerst als kind van die wereldscène toe en kopieer dan de globale markertransform. Daardoor behoudt ze haar eigen wereldbeweging wanneer de speler het model vervolgens draait. [Instanties en levensduur](../concepten/instanties-en-levensduur.md) · [Godot 4.5, Timer](https://docs.godotengine.org/en/4.5/classes/class_timer.html).

Olij zet de transform van de losse huls aanvankelijk vóór hij de instantie aan de scèneboom toevoegt. Bij het testen corrigeert hij die volgorde en verlaagt hij ook de beginsnelheid. In de lescode stellen we meteen de **globale** pose in nadat de body haar parent heeft gekregen. Dan is duidelijk ten opzichte van welke scèneboom die transform geldt. De eenheidsvector langs +Y geeft hier een beginsnelheid van 1 meter per seconde, zodat je de korte beweging kan volgen. [Deel 4, 11:07–11:36 en 14:33–14:44](https://www.youtube.com/watch?v=mSBFU-gq0MY&t=873s).

```mermaid
flowchart TD
    A["Slede bereikt eindpunt"] -->|"_eject_and_load() / EjectAndLoad()"| B{"Wat zat in de kamer?"}
    B -->|"geladen"| C["Instantie van Casing.tscn met Bullet zichtbaar"]
    B -->|"huls"| D["Instantie van Casing.tscn met Casing zichtbaar"]
    B -->|"leeg"| E["Kamer op leeg zetten"]
    C --> E
    D --> E
    E --> F["MagazineSnapZone.picked_up_object opvragen"]
    F --> G{"Magazijn kan één item afstaan?"}
    G -->|"ja · take_round() / TakeRound()"| H["Kamer geladen · LoadedBullet aan"]
    G -->|"nee"| I["Kamer leeg · beide meshes uit"]
    H -->|"action_pressed(pickable)"| J["Kamer huls · FiredBullet aan"]
```

Olij bewaart de kamertoestand in `Gun.gd` en de voorraad in `Magazine.gd` op het losse magazijn. Voeg voor de les onder de magazijn-pickable een kindnode `Magazine` toe met [magazine.gd](code/gdscript/magazine.gd) of [Magazine.cs](code/csharp/Magazine.cs). Die node beheert de voorraad per instantie. Koppel op `AnimationPlayer` de `MagazineSnapZone`, de twee meshes onder `slide`, `CasingSpawnPoint` en `Casing.tscn`. Het script leest de zonebezetting via `picked_up_object` zodra de slede haar eindpunt bereikt. In de visuele lesproef zet een triggerdruk de kamer van **geladen** naar **huls**. De voorraad verandert op dat moment niet. [Codeoverzicht](code/index.md) · [Afgewerkt Gun.gd](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/blob/d11951d/objects/part4/Gun.gd).

![Godot 3-code waarin een magazijnteller twee zichtbare meshes aanstuurt](afbeeldingen/video-4-magazijncode.png)

*Olij toont met `Bullet01` en `Bullet02` een voorbeeld van voorraadweergave. Bij nul verdwijnen beide en bij één blijft alleen de bovenste zichtbaar. Voor de eerste lesproef volstaat het om de teller op de node `Magazine` te volgen. Zo kan je de voorraad controleren vóór je die aan meshes koppelt.*

**Probeer zelf.** Begin met drie items in het magazijn. Trek de slede volledig terug. Je ziet `LoadedBullet` en de teller staat op twee. Druk de trigger in. Nu zie je `FiredBullet` en blijft de teller op twee. Trek opnieuw en volg de losse instantie in de Remote Scene Tree. Herhaal de proef zonder triggerdruk en verklaar waarom de losse instantie nu de andere mesh toont. Laatste proef: haal het magazijn uit de zone en bedien de slede. De oude inhoud verschijnt nog in de wereld en de kamer blijft daarna leeg.
