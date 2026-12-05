# DownCraft Premium – RTM Tool pour Minecraft PS3

Outil de modding en temps réel (RTM) pour **Minecraft: PlayStation 3 Edition**, en C# WinForms (.NET Framework 4.7.2). La solution contient deux versions :

- **DownCraft CFW** : connexion par **CCAPI** (console en CFW) ou **TMAPI** ;
- **DownCraft HEN** : connexion par **PS3MAPI / webMAN MOD** (console en HEN) ou **TMAPI**.

Options disponibles : Host Options, Editing Changer, Non Host Options, Visual Options, Mini-Games, Name Changer et Settings (couleurs, image du bandeau).

## Version du jeu prise en charge

- **Minecraft: PlayStation 3 Edition – BLES01976**, avec la **dernière mise à jour (1.84)**.
- Les options écrivent à des adresses mémoire fixes. Avec une autre version du jeu, elles ne fonctionnent pas ou font planter Minecraft.

## Prérequis

- Windows avec **.NET Framework 4.7.2** ou plus récent.
- Une PS3 sur le même réseau local que le PC, et selon la version :
  - **CFW** : CCAPI (2.60 ou plus) installé sur le PC et sur la console ;
  - **HEN** : webMAN MOD avec PS3MAPI activé sur la console (port 7887). Rien à installer sur le PC ;
  - **TMAPI** (dans les deux versions) : ProDG Target Manager (SN Systems).

## Utilisation

1. Télécharge le `.zip` dans l'onglet [Releases](../../releases), puis extrais-le.
2. Ouvre le dossier `CFW` ou `HEN` selon ta console, puis lance `DownCraft.exe`. Les DLL doivent rester à côté de l'exe.
3. L'appli s'ouvre centrée, sur l'onglet **Connection**. Clique sur **Connect** :
   - **Oui** = HEN / CCAPI ;
   - **Non** = TMAPI.
4. Une fois dans un monde, active les options.

## Compiler

1. Ouvre `DownCraft Premium.sln` dans Visual Studio 2019 ou plus récent, avec la charge de travail « Développement .NET Desktop ».
2. Lance la génération en **Release**. Chaque projet produit `DownCraft.exe` dans `<projet>/bin/Release/`.

Ou bien, en ligne de commande :

```powershell
msbuild "DownCraft Premium.sln" /p:Configuration=Release
```

Les DLL d'interface (Guna.UI, Guna.UI2, MetroFramework) sont dans `lib/`. Aucun paquet NuGet n'est nécessaire.

## Avertissements

- **Risque de bannissement** : utiliser des mods en ligne sur le PSN va à l'encontre des conditions d'utilisation de Sony et de Mojang, et peut faire bannir ta console. Plusieurs options (gel de la console d'autres joueurs, renvoi au XMB, etc.) gênent les autres joueurs. Utilise l'outil de préférence dans tes propres mondes, hors ligne ou entre amis consentants.
- Certaines options peuvent faire planter Minecraft, et certaines options en boucle ne s'arrêtent qu'en relançant le jeu.
- Logiciel fourni **tel quel**, sans garantie. Utilisation à tes propres risques.
- **Guna.UI / Guna.UI2** (Sobatdata Software) et **MetroFramework** sont des bibliothèques d'interface tierces, soumises à leur propre licence.

## Crédits

- **DownCraft** : auteur original *Misakiii*. Offsets : NELUxP MoDz, Mayhem Modding, Dublin Modz, Misakiii.
- **PS3Lib** (CCAPI, TMAPI) : iMCSx. **PS3ManagerAPI** : _NzV_.
