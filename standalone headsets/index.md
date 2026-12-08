---
title: "Standalone headsets"
section_title: "Standalone headsets"
section_url: /standalone/
---

# Standalone headsets

Standalone headsets zijn populairder dan headsets die altijd verbonden moeten blijven aan een computer. Daarom geven we hier een overzicht van de stappen die nodig zijn om een project in Godot werkende te krijgen op een standalone headset. Om het proces vlotter te verlopen, gaan we niet via de Meta Store of de Google Play Store, maar zullen we een .apk-bestand (de Androidversie van een .exe) bouwen dat we dan *sideloaden* met behulp van SideQuest.

Voor de renderer zijn er conflicterende adviezen in de documentatie: "The current recommendation is to use the Mobile renderer for any desktop VR project, or any project running on a standalone headset like the Meta Quest 3.", maar ook "It is highly advisable to use the compatibility renderer (OpenGL) for the time being when targeting Android based XR devices.". Probeer dus in de eerste plaats de mobile renderer en, als die niet werkt, de compatibility renderer voor deze uitleg.

## Stap 1: OpenJDK

Android development vereist Android Studio en deze tool is nauw gelinkt aan het Java platform. Daarom moeten we de "Java Development Kit" installeren. [De documentatie](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_android.html) raadt aan versie 17 te gebruiken, ook al zijn er intussen nieuwere versies.

![kies de MSI als makkelijkste optie](./afbeeldingen/versie-jdk.png)

## Stap 2: Android SDK

De Android SDK is een specifiekere SDK dan de JDK. Hij dient, zoals de naam het zegt, voor Android. Je downloadt hem [hier](https://developer.android.com/studio/). In dit geval wordt het *niet* aangeraden een oudere versie te gebruiken. De versie op het moment van schrijven is niet "Iguana", maar "Rabbit".

Tijdens het installeren kan je niet alle onderdelen aanduiden die in de Godot documentatie vermeld worden. Dat is niet erg. Kies wat al mogelijk is en kies dan om een nieuw project aan te maken. In dat project ga je naar "Tools → SDK Manager" en kies je de onderdelen die je nog niet kon aanduiden (met name CMake en NDK).

*Opmerking van de lector: Ik zag "Android SDK Command-line Tools (latest)" niet tussen de mogelijke onderdelen, maar heb het allemaal wel aan de praat gekregen.*

## Stap 3: configureren in Godot

Hier moet je de locaties van de vereiste tools instellen als Godot project settings.

![eerst editor settings](./afbeeldingen/editor_settings.webp)

![dan Android editor settings](./afbeeldingen/android_editor_settings.webp)

Als je niet zeker bent waar je de Java SDK nu precies hebt geïnstalleerd, kan je in een nieuwe Git Bash shell uitvoeren: `echo $JAVA_HOME`

## Volgende stappen in de documentatie

De volgende stappen betreffen het instellen van icoontjes en het exporteren voor de Google Play Store. We slaan deze stappen over.

## XR-specifieke documentatie

We moeten ook een paar XR-specifieke stappen doorlopen. Deze vinden we [hier](https://docs.godotengine.org/en/stable/tutorials/xr/deploying_to_android.html) in de documentatie.

Hier moeten we de "Android Build Template" installeren. 

![Android Build Template](./afbeeldingen/android_gradle_build.webp)

Als alles goed verloopt, zie je na uitvoering een folder "android" in je project staan.

Je kan best ook de "vendors plugin" installeren. Dit is niet absoluut noodzakelijk in de nieuwste versies van Godot (4.6+), maar geeft wel toegang tot apparaatspecifieke functionaliteit die niet opgenomen is in een gemeenschappelijke basis. Dit doe je via de Asset Store → "Godot OpenXR Vendors".

![Android Build Template](./afbeeldingen/settings_android_meta_quest.webp)

## One-click deploy

Via "one-click deploy" kan je meteen de Androidversie op je headset runnen. Dit lijkt dus sterk op de gewone werkwijze via Link, maar het is wel degelijk de Androidversie, waarbij je ook de remote debugging van Godot kan gebruiken.

![Android one click deploy](android_one_click_deploy.webp)

Dit is dus zowat halverwege development op PC en een echte standalone app.

## Headset in developermodus

Om eigen applicaties te runnen, moet je Quest headset in developermodus staan. We volgen de [Meta documentatie](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/).

### Joining or creating a team

Je hoeft geen team aan te maken. De lector heeft er al een voorzien. We zullen registreren in de les.

### Verify your account

Dit zou al in orde moeten zijn.

### Enable developer mode

Dit is via de GSM-app Meta Horizon Link. Zie de screenshots ind e documentatie van Meta.

### Install the Oculus ADB Drivers

Deze zijn nodig om van op je PC debugging te doen van software op een aangesloten Androidapparaat. Installeer ze.

## Sidequest

Als we de Androidversie alleen kunnen runnen wanneer we verbonden zijn aan onze PC, is het niet echt een Androidversie. 
Je zou nu je project moeten kunnen exporteren in Godot via de balk bovenaan: Project → Export → Export Project.
Dit zou een .apk moeten opleveren.

Om die uit te voeren op de headset, gebruiken we [SideQuest](https://sidequestvr.com/).
Je moet zowel de PC-app als de headset app installeren.
Die eerste heeft de ADB-drivers nodig, die tweede vereist dat je headset in developermodus staat. 
Dat zou allebei in orde moeten zijn op dit punt.

Je installeert beide volgens [deze instructies](https://sidequestvr.com/setup-howto).
Het kan zijn dat je na installeren best beide apparaten herstart. (Dit was toch nodig voor de lector.)

Daarna kan je sideloaden. Hiervoor verbind je beide apparaten en sleep je de eerder aangemaakte .apk file in het venster van Sidequest.
Als je dan de headset opzet, zou je een aantal menu's moeten zien waarmee je kan toelaten dat de app op je headset wordt geïnstalleerd.

Run na installatie de app. Als alles goed verlopen is, is je project nu standalone speelbaar.

## Over AI-gebruik
Deze pagina is geschreven zonder behulp van AI.
