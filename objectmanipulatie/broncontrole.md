---
title: "Broncontrole objectmanipulatie"
section_title: "Objectmanipulatie"
section_url: /objectmanipulatie/
---
# Broncontrole objectmanipulatie

De voorbeelden en tijdcodes in de les volgen de Engelse ondertitelsporen van delen 2 en 3, uitgegeven via YouTube. De bijschriften zijn gecontroleerd aan de hand van de bijbehorende videoframes. [Bronvideo's](links.md) · [Afbeeldingsbronnen](afbeeldingen/BRONNEN.md).

De officiële XR Tools-documentatie is geraadpleegd voor de precieze uitlijning met een snapgrijppunt en het onderscheid tussen het moduslabel **Range**, de afstandsinstelling **Grab Distance** en de detectiemaskers. Voor de signaalnamen en het argument van `has_dropped` is de bestaande versiecontrole van XR Tools 4.5.1 gebruikt. [Grab Points](https://godotvr.github.io/godot-xr-tools/docs/grab_point/) · [Snap Zone](https://godotvr.github.io/godot-xr-tools/docs/snap_zone/).

De uitbreiding voor deel 4 gebruikt de aangeleverde HTML-notitie `Muziek/samenvatting video part 4.html` met screenshots en de tutorialrepository op commit `d11951d` (`Gun.gd`, `Gun.tscn`, `Magazine.gd`, `Casing.gd`, `Casing.tscn` en `Main.tscn`). Na het aanpassen van de netwerkpermissies zijn de Engelse ondertitels van deel 3 en deel 4 opgehaald. Voor deel 4 is de tekst tot 15:00 naast de notities en eindcode gelegd. De ondertitels bevestigen de correcties aan het minteken, de reset bij loslaten, de physicslagen en de volgorde en snelheid bij het instantiëren van de huls. Het tijdstip van de tussentijdse lege aanroep van `xform_inv()` is alleen met het screenshot gestaafd. De scènehiërarchie voor de slede en de kamermeshes is opnieuw vergeleken met de ondertitels en `Gun.tscn`. De les behoudt de naam `SlideOrigin` voor `SlidePivot` en plaatst het eigen lesgedrag op de bestaande `AnimationPlayer`, zodat het addon-script op de pickable-root blijft staan. Laag 19 en de visuele triggerproef zijn leskeuzes voor Godot 4.5. [Tutorialproject](https://github.com/BastiaanOlij/godot-xr-tools-tutorial/tree/d11951d) · [XR Tools 4.5.1](https://github.com/GodotVR/godot-xr-tools/tree/4.5.1) · [Godot 4.5, RigidBody3D](https://docs.godotengine.org/en/4.5/classes/class_rigidbody3d.html).

In Godot 4.5 stable met XR Tools 4.5.1 zijn de herziene GDScript-voorbeelden headless geladen. Een proef met een tijdelijke scène controleerde de beginstand en de reset van de slede na een gesimuleerd `dropped`-signaal, samen met voorraad, kamertoestand, meshwissel, beide uitgeworpen varianten en afhandeling van `timeout`. De proef simuleerde bezetting van de snapzone en een triggerdruk. C# en XR-invoer zijn niet uitgevoerd.

Headless Chromium heeft de vier Mermaid-diagrammen gerenderd met Mermaid 11.4.1 uit het lokale npm-pakket. De Jekyll-builds met leeg baseurl en met het repositorypad doorstonden de linkcontrole.
