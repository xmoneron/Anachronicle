# 🧭 Spécification & Cadrage Technique Front-End (Dashboard Blazor)

> **Statut :** Document de référence & de traçage officiel
>
> **Cible :** `src/Anachronicle.Dashboard`
>
> **Prototype visuel interactif :** `docs/designs/dashboard_mockup.html`

## 1. Contexte & Stratégie d'Implémentation

### A. Principe d'implémentation directe

L'implémentation du Front-End (Dashboard Blazor) embarque directement le socle complet sans étape intermédiaire :

1. La mise en place des dépendances graphiques (Tailwind CSS, polices, packages NuGet).

2. L'intégration de la charte graphique et du Layout principal (`MainLayout.razor`).

3. L'implémentation des composants atomiques réutilisables en même temps que le rendu de la vue de suivi des tâches.

Ce document constitue la **spécification d'architecture et de design** de référence pour tout développement sur l'interface.

## 2. Identité Visuelle & Tokens Graphiques

L'interface adopte un style **Dark Operations / Monitoring haute densité**, optimisé pour une consultation instantanée et responsive (desktop et mobile).

### A. Palette de Couleurs (Base Tailwind Slate)

| Rôle Visuel | Token Tailwind | Valeur Hex | Usage |
| :--- | :--- | :--- | :--- |
| **Arrière-plan Global** | `bg-slate-950` | `#020617` | Fond d'écran général (`body`, main canvas) |
| **Cartes & Surfaces** | `bg-slate-900` | `#0f172a` | Cartes de tâches, barres d'outils, modales |
| **Surfaces Encaissées** | `bg-slate-950/80` | `#020617` | Blocs de code, checklists, sous-blocs de contexte |
| **Bordures par défaut** | `border-slate-800` | `#1e293b` | Délimitation des cartes et séparateurs |
| **Bordures survol** | `hover:border-slate-700` | `#334155` | Retour visuel au hover |
| **Texte Principal** | `text-slate-100` | `#f8fafc` | Titres, identifiants majeurs, données clés |
| **Texte Secondaire** | `text-slate-400` | `#94a3b8` | Descriptions, sous-titres, libellés |
| **Texte Atténué** | `text-slate-500` | `#64748b` | Horodatages, compteurs inactifs |

### B. Accents Sémantiques & Directives MCP

Chaque couleur possède un rôle fonctionnel exclusif :

* **Cyan (`#38bdf8` / `text-cyan-400`, `bg-cyan-950/60`, `border-cyan-800`) :** Le Flux opérationnel, tâches actives, barres de progression, statut MCP Ready.
* **Émeraude (`#34d399` / `text-emerald-400`, `bg-emerald-950`, `border-emerald-800`) :** Le Stock documentaire, livrables validés, connexion API saine.
* **Ambre (`#fbbf24` / `text-amber-300`, `bg-amber-950/40`, `border-amber-800`) :** Directive MCP `PRAGMATIC_NO_CHALLENGE`, tâches d'investigation de bugs.
* **Rose (`#fb7185` / `text-rose-400`, `bg-rose-950`, `border-rose-800`) :** Badges `HOTFIX`, erreurs critiques, exceptions de prod.
* **Indigo (`#818cf8` / `text-indigo-300`, `bg-indigo-950/40`, `border-indigo-800`) :** Directive MCP `ARCHITECTURAL_AUDIT`, tâches de reverse engineering.

## 3. Typographie

Deux familles de polices Google Fonts doivent être chargées dans `App.razor` :

```html
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@400;500;700&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
```

1. **Interface UI (Sans-serif) : `Plus Jakarta Sans`**
   * Poids : 400 (Regular), 500 (Medium), 600 (Semi-bold), 700 (Bold).
   * Rôle : Navigation, libellés, corps des tâches, boutons.
2. **Code & Identifiants (Monospace) : `JetBrains Mono`**
   * Poids : 400 (Regular), 500 (Medium), 700 (Bold).
   * Rôle : Identifiants (`TASK-YYYYMMDD-XXX`), noms d'agents (`Agent-Dev`), branches git, diffs, stacktraces.

## 4. Architecture des Composants Razor Cibles

L'arborescence des composants dans `src/Anachronicle.Dashboard` doit respecter cette structure :

```text
src/Anachronicle.Dashboard/
├── Components/
│   ├── Common/                          <-- Composants UI réutilisables
│   │   ├── StatusBadge.razor            <-- Hotfix, BugInvestigation, Feature, ReverseEng
│   │   ├── DirectiveBanner.razor        <-- Bannière explicite PRAGMATIC vs AUDIT
│   │   ├── ProgressBar.razor            <-- Progression des todos (0-100%)
│   │   ├── PulseIndicator.razor         <-- Point vert/cyan clignotant temps réel
│   │   └── MarkdownViewer.razor         <-- Rendu Markdig sécurisé pour les livrables
│   ├── Layout/
│   │   └── MainLayout.razor             <-- Header global, statut API/MCP, bascule Flux/Stock
│   └── Pages/
│       ├── TasksView.razor              <-- Vue 1 : Grille des tâches en cours
│       ├── TaskDetailModal.razor        <-- Modale de détail avec handoff et todos
│       └── DeliverablesView.razor       <-- Vue 2 : Bibliothèque documentaire (Stock)
```

### A. Rôle des Composants Clés

* **`DirectiveBanner.razor` :** Matérialise visuellement la directive prioritaire de l'agent.
  * Si `PRAGMATIC_NO_CHALLENGE` : bouclier ambre 🛡️ avec consigne d'interdiction de refactoring.
  * Si `ARCHITECTURAL_AUDIT` : ampoule indigo 💡 avec invitation au challenge structurel.
* **`StatusBadge.razor` :** Pilule compacte (`font-mono`, `text-[11px]`) stylisant les types `TaskRecordType` et statuts `TaskRecordStatus`.
* **`MarkdownViewer.razor` :** Utilise `Markdig` pour parser les rapports d'investigation Datadog ou les synthèses d'agents, nettoyé par `HtmlSanitizer`.

## 5. Dépendances Techniques Requises

À injecter dans `src/Anachronicle.Dashboard/Anachronicle.Dashboard.csproj` lors de la mise en place du Dashboard :

```xml
<ItemGroup>
  <!-- Rendu Markdown performant -->
  <PackageReference Include="Markdig" Version="0.38.0" />
  
  <!-- Protection XSS sur le HTML généré à partir du Markdown -->
  <PackageReference Include="HtmlSanitizer" Version="8.1.600" />
</ItemGroup>
```

### Intégration Tailwind CSS

Pour rester aligné avec la légèreté du projet sans alourdir le repository avec un environnement Node.js complexe :

* **Développement initial :** Injection du CDN Tailwind configuré dans `App.razor` ou utilisation de l'exécutable autonome `tailwindcss standalone CLI`.
* **Configuration des classes :** La palette sombre Slate et la police JetBrains Mono sont déclarées comme standard.

## 6. Checklist Technique d'Implémentation Front-End

Étapes concrètes de réalisation :

* [ ] Vérifier la présence du mockup `docs/designs/dashboard_mockup.html` comme modèle visuel strict.
* [ ] Ajouter les packages `Markdig` et `HtmlSanitizer` au `.csproj` du Dashboard.
* [ ] Configurer `App.razor` avec les polices web (`Plus Jakarta Sans` et `JetBrains Mono`) et les classes Tailwind.
* [ ] Implémenter les composants atomiques (`Common/`) en s'assurant qu'ils restent sans dépendance directe à l'API (composants purs de présentation).
* [ ] Mettre à jour `MainLayout.razor` pour afficher l'en-tête technique (titre Anachronicle, statut API, indicateur MCP).
* [ ] Relier la vue principale aux données de `TaskRecord` issues de l'API (`GET /api/tasks`).
* [ ] Valider que le build `dotnet build Anachronicle.sln` passe sans avertissement ni régression.