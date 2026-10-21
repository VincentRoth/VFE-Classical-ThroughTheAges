# VFE Classical – Through The Ages + Republic Lectern : conception (v3)

## Contexte
Les trois républiques de VFE Classical (`VFEC_CentralRepublic`, `VFEC_WesternRepublic`, `VFEC_EasternRepublic`) restent Neolithic quoi que fasse le joueur. Elles doivent progresser avec l'ère technologique du joueur (avancée par Tribals 3, Tech Advancing ou World Tech Level). Ralliées, elles reçoivent l'équipement militaire choisi par le joueur depuis le **Pupitre de la République**. Non ralliées, elles utilisent l'équipement par défaut du mod.

On livre **deux mods** :
1. **`VFEClassical_RepublicLectern`** : le hub. Il apporte le bâtiment, la fenêtre à onglets, le raccourci vers les menus sénateurs et un point d'extension par défs, pour d'autres modules (gestion d'empire, conquêtes, voir Faction Territories and Vassalage 3626725895 et RimPacts 3762723122).
2. **`VFEClassical_ThroughTheAges`** : progression technologique et arsenal. Il dépend du premier et y enregistre son onglet « Arsenal ».

## Constats de l'exploration
- **PerkToggle** : un seul fichier C# partagé, deux csproj (1.6 en net472, 1.7 en net10.0), `LoadFolders.xml`, `Deploy-Mod.ps1`, patch Harmony manuel dans une classe `[StaticConstructorOnStartup]`. Il n'a ni `Mod`, ni `Defs`, ni `Languages` : ces parties sont à créer. Les membres privés de VFEC se lisent par `Traverse` (décalage de types Unity 1.6/1.7). VFEC n'a pas de dossier 1.7 et charge sa DLL 1.6.
- **Républiques** : 3 défs héritées de `VFEC_RepublicBase`, toutes Neolithic. Le ralliement est `WorldComponent_Senators.Instance.Permanent[faction]`.
- **PawnKinds militaires** (`PawnKinds_Republic.xml`) : `VFEC_RepublicTownGuard`, `Legionnaire`, `Archer`, `Auxilia`, `ScorpionOperator`, `Centurion`, `Praetorian`. Les civils (`Villager`, `Trader`, `Senator`) gardent la toge `VFEC_Toga`. Légionnaires, centurions et prétoriens utilisent le coloriage de faction VEF (`VFECore.PawnKindDefExtension`, listes de parties et de couches dont `VFEC_OuterShell`) et des boucliers VEF.
- **Matières VFEC** : `VFEC_Bronze` est une matière `Metallic` (armure tranchante 0,85). Aucun objet VFEC n'impose de matière : Spatha, Dagger, armures et casques de légionnaire et de centurion acceptent `Metallic` et `Woody`, la Wreath `Metallic`, la Toga `Fabric` et `Leathery`. Le javelot, le scorpion et le bouclier lourd n'ont pas de matière modifiable (bouclier : `Leathery`). Le gladius est vanilla.
- **Menu sénateurs** : `VFEC.Senators.Dialog_SenatorInfo(FactionExtension_SenatorInfo, List<SenatorInfo>, bool canInteract = true)` avec les champs `Faction` et `Caravan`. L'onglet Factions l'ouvre en lecture seule, l'option de caravane sur une ville l'ouvre en interactif. Il n'y a ni bouton principal ni gizmo.
- **Niveau du joueur** : Tribals et Tech Advancing écrivent `Faction.OfPlayer.def.techLevel`. World Tech Level ne modifie pas les défs, il filtre à la génération (`FactionDef.techLevel`, `ThingDef.techLevel`).
- **Mods de référence** : RimPacts expose un onglet principal (`MainButtonDef`) et des défs pour les extensions XML ; Faction Territories s'appuie sur des gizmos de colonies et un mode de carte. Aucun des deux n'a d'API publique par événements.

## Réponse sur les défs de faction
Aucune nouvelle `FactionDef`. Le mod adapte au runtime les défs déjà chargées. L'équipement n'est pas réécrit sur les PawnKinds : il est imposé à la génération du pawn.

## Paliers gérés
Neolithic (état d'origine de VFEC, restauré par `BaselineSnapshot`), **Medieval, Industrial, Spacer, Ultra** (4 profils). Animal est traité comme Neolithic. Archotech et Undefined sont ignorés : le dernier palier valide est conservé.

---

## Mod 1 : `VFEClassical_RepublicLectern`

### Bâtiment et gizmos
- **`TTA`-indépendant** : `Lectern_RepublicLectern` (`ThingDef` bâtiment). Coût, recherche et texture à fixer (point ouvert).
- **Gizmos du bâtiment** :
  - « Ouvrir le Pupitre » (fenêtre à onglets).
  - Un gizmo « Sénateurs de X » par république qui a des sénateurs : ouvre `Dialog_SenatorInfo`, via `AccessTools` et les extensions de la faction.
- **Lecture seule** : le gizmo ouvre `Dialog_SenatorInfo` avec `canInteract = false`, comme le bouton de l'onglet Factions. Les actions interactives (pots-de-vin, faveurs) restent réservées aux caravanes sur place.

### Point d'extension
- **`Lectern_PanelDef : Def`** : `label`, `icon`, `order`, `workerClass` (classe qui dessine l'onglet), `visibleWhen` (condition, optionnelle).
- La fenêtre `Dialog_Lectern` liste les `Lectern_PanelDef` chargés. Onglet intégré : « Sénateurs » (liste des républiques et accès aux menus). Les autres mods ajoutent leurs onglets par XML et par une classe C#, sans patch.
- Le hub n'a aucune dépendance sur Through The Ages.

### Structure
```
About/About.xml                 dibolic.VFEClassical.RepublicLectern ; dépend de VFEC ; loadAfter VFEC
LoadFolders.xml, Deploy-Mod.ps1, README.md, DESIGN.md
1.6/Assemblies/, 1.7/Assemblies/
Defs/ThingDefs/, Defs/PanelDefs/
Textures/Lectern/, Languages/English|French/Keyed/
Source/ : LecternPanelDef, Dialog_Lectern, Building_RepublicLectern, Panel_Senators, Source/*.csproj (1.6 et 1.7)
```

---

## Mod 2 : `VFEClassical_ThroughTheAges`

### 1. Synchronisation du niveau (`TechSyncComponent : GameComponent`)
- **Lecture du niveau du joueur** : `Faction.OfPlayer.def.techLevel`, ou `WorldTechLevel` si le réglage le demande (réflexion). Période : environ 2500 ticks, plus un recalcul au chargement et au ralliement.
- **Factions suivies** :
  - **Ralliées** (`Permanent`) : toujours.
  - **Non ralliées** : seulement si l'option « les républiques progressent même sans alliance » est active (désactivée par défaut). Pour une partie où elles sont adversaires.
- **Niveau effectif** : `min(niveau joueur, Ultra)`, sans régression sauf réglage.
- **Application** (`TierApplier`) : réécrit sur la def de la faction le `techLevel` (option), les marchands (`caravanTraderKinds`, `baseTraderKinds`, `visitorTraderKinds`) et les `pawnGroupMakers` du profil de palier. Elle se rejoue à chaque chargement. `BaselineSnapshot` conserve l'état d'origine.
- **Sauvegarde** : palier appliqué par faction, dans le `GameComponent`. Une lettre signale chaque changement d'ère.
- **Hors périmètre** : la progression du joueur. Les pawns déjà générés gardent leur équipement.

### 2. Équipement par PawnKind (sans lots)
- Chaque PawnKind militaire est géré **individuellement** (7 types : `TownGuard`, `Legionnaire`, `Archer`, `Auxilia`, `ScorpionOperator`, `Centurion`, `Praetorian`). Les civils sont exclus et gardent la toge.
- **`TTA_PawnKindGearDef`** : décrit les emplacements d'un PawnKind :
  - arme principale ;
  - armure de torse ;
  - casque ;
  - bouclier (optionnel) ;
  - emplacements d'apparel libres (par exemple couronne, jambières).
  Chaque emplacement a une liste d'objets autorisés (catégorie) et une couleur.
- **`TTA_TierProfileDef`** (Medieval, Industrial, Spacer, Ultra) : pour chaque PawnKind, l'équipement **par défaut** du palier. Il contient aussi la liste de matières autorisées du palier (`allowedStuffs`), les marchands et les `pawnGroupMakers`. Les objets par défaut ne sont soumis à aucune restriction de technologie.
- **Matière** : le **bronze** (`VFEC_Bronze`) est la matière par défaut chaque fois que l'objet accepte `Metallic`. Le choix reste libre dans une courte liste : l'intersection de `allowedStuffs` du palier et de `stuffCategories` de l'objet (le bronze, plus par exemple l'acier ou le bois selon l'ère). Pour un objet sans matière modifiable, aucune liste n'est proposée.

### 3. Équipement à la génération (`LoadoutApplier`, Harmony)
- Postfix sur la génération des pawns (`PawnGenerator.GeneratePawn`, signature à confirmer en 1.6 et 1.7). Si la faction de la requête est une république, que le PawnKind est militaire et que le palier dépasse Neolithic, le postfix remplace l'équipement généré par celui du PawnKind.
- **Source de l'équipement** : le loadout du joueur pour une république ralliée (sinon le défaut du palier), et toujours le défaut du palier pour une non ralliée.
- **Qualité** : celle de l'`itemQuality` du PawnKind. **Couleur** : celle de l'emplacement (« couleur de faction » par défaut, VEF), appliquée via `CompColorable`. Les objets non colorables l'ignorent, et l'interface l'indique.

### 4. Onglet « Arsenal » du Pupitre (`Lectern_PanelDef` + `Panel_Arsenal`)
- Un onglet par république ralliée (en lecture seule pour les autres, avec leur défaut), plus « Appliquer à toutes les républiques » et « Copier vers un autre PawnKind ».
- **Colonne gauche** : les 7 PawnKinds. **Colonne centrale** : les emplacements (objet, matière, couleur). **Colonne droite** : un **aperçu** du pawn équipé.
- **Aperçu** : `PortraitsCache` d'un pawn temporaire du PawnKind, équipé du loadout courant. Le pawn n'est jamais ajouté au monde (`Pawn.Discard` à la fermeture). L'aperçu se rafraîchit à chaque changement.
- **Sélecteur d'objets** : seuls apparaissent les objets dont le `techLevel` est inférieur ou égal à l'ère courante de la république, **et** qui sont débloqués : `ThingDef.IsResearchFinished` ou prérequis de recherche de la recette terminés. Les objets sans recette ne se choisissent que par les profils par défaut. Une ère médiévale ne propose donc jamais d'armure ultra.
- **Boutons de palier** : un bouton par palier (Medieval, Industrial, Spacer, Ultra) positionne l'équipement par défaut de ce palier, soit sur le PawnKind sélectionné, soit sur tous. Actif seulement si le palier est inférieur ou égal à l'ère courante ; les objets par défaut ne sont pas restreints par la technologie.
- **Stockage** : loadouts par république et par PawnKind dans le `GameComponent` (donc dans la sauvegarde).

### 5. Réglages du mod (`Mod` + `ModSettings`, minimaux)
Source du niveau (joueur ou World Tech Level), progression des républiques non ralliées, modification de `FactionDef.techLevel`, régression autorisée, journal de debug.

### 6. Compatibilité
- **World Tech Level** : si son niveau est inférieur au palier d'une république, il remplace des objets à la génération. Le mod détecte ce cas et affiche un avertissement dans l'Arsenal et dans les réglages.
- **Tribals / Tech Advancing** : lecture seule de `Faction.OfPlayer.def.techLevel`.
- **VFEC** : `Traverse` / `AccessTools` pour tout membre non public.
- **Versions** : 1.6 et 1.7.

### Structure
```
About/About.xml                 dibolic.VFEClassical.ThroughTheAges ; dépend de VFEC et du Pupitre ; loadAfter des deux
LoadFolders.xml, Deploy-Mod.ps1, README.md, DESIGN.md
1.6/Assemblies/, 1.7/Assemblies/
Defs/PanelDefs/, Defs/PawnKindGearDefs/, Defs/TierProfileDefs/
Languages/English|French/Keyed/
Source/ : TechSyncComponent, TierApplier, BaselineSnapshot, TierProfileDef, PawnKindGearDef,
          LoadoutApplier, ItemAvailability, StuffPolicy, Panel_Arsenal, PawnPreview,
          TTAMod, Compat/WorldTechLevel, Source/*.csproj (1.6 et 1.7)
```

---

## Fichiers à réutiliser (pour les deux mods)
- `VFEClassical_PerkToggle\Source\VFEC_PerkToggle.csproj` et `Source\1.7\VFEC_PerkToggle.csproj` (références Harmony, VEF, VFEC, Assembly-CSharp).
- `VFEClassical_PerkToggle\LoadFolders.xml`, `Deploy-Mod.ps1`, `About\About.xml`.

## Étapes
1. Créer `VFEClassical_ThroughTheAges\DESIGN.md` avec cette conception, puis les squelettes des deux mods (About, LoadFolders, csproj, Deploy).
2. Lectern : `Lectern_PanelDef`, `Dialog_Lectern`, bâtiment, gizmos, onglet Sénateurs.
3. Through The Ages, niveau : `BaselineSnapshot`, `TierApplier`, `TechSyncComponent`.
4. Défs `PawnKindGearDef` et `TierProfileDef` (4 profils), après lecture des `ThingDef` et PawnKinds de VFEC et de vanilla.
5. `LoadoutApplier` : postfix de génération, matière (bronze), couleur, vérifié en 1.6 puis 1.7.
6. Onglet Arsenal : sélecteur, aperçu, boutons de palier, traductions.
7. Réglages, compatibilité World Tech Level, README des deux mods.

## Vérification
- **Compilation** : `dotnet build` des csproj des deux mods, puis `Deploy-Mod.ps1 -WhatIf`.
- **En jeu (1.6)** :
  - Pupitre : le gizmo ouvre la fenêtre, et celui des sénateurs ouvre le menu de la bonne république en lecture seule.
  - Mode dev : passer `Faction.OfPlayer.def.techLevel` à chaque ère ; lettre et palier de chaque république corrects.
  - Générer des pawns de chaque type : équipement, matière (bronze par défaut) et couleur doivent correspondre au loadout (république ralliée) ou au défaut (sinon).
  - Arsenal : liste d'objets limitée par ère et par recherche, boutons de palier inactifs au-delà de l'ère, aperçu à jour, « Appliquer à toutes » fonctionnel.
  - Les civils gardent la toge.
  - Option « sans alliance » : désactivée, une république non ralliée reste Neolithic ; activée, elle suit l'ère avec le défaut du palier.
  - Sauvegarder et recharger : paliers et loadouts persistent ; Neolithic restauré identique à l'origine.
  - Tester avec World Tech Level actif et vérifier l'avertissement.
- Répéter une passe courte en 1.7.

## Points ouverts (à trancher à l'implémentation)
- Coût, recherche et texture du Pupitre.
- Valeurs précises de `allowedStuffs` par palier, et comportement quand le bronze n'est pas accepté par l'objet.
- Un villageois (`Apparel_TribalA`) doit-il aussi passer à la toge aux paliers supérieurs ?
- Signatures de `PawnGenerator.GeneratePawn` (1.6 / 1.7) et de l'API de World Tech Level.
- Interaction avec le coloriage de faction VEF (`VFEC_OuterShell`).
