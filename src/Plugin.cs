using System;
using Jellyflix.Fiches.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyflix.Fiches;

/// <summary>
/// Jellyflix Fiches : Fiche en fenêtre, aperçu au survol et pastilles qualité.
/// Ses scripts (dossier Web) sont chargés dans le client web par Jellyflix Core.
/// </summary>
public sealed class Plugin : BasePlugin<PluginConfiguration>
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
    }

    public override string Name => "Jellyflix Fiches";

    public override Guid Id => Guid.Parse("3bce02cc-1112-417f-bc36-d47f9a754f7f");

    public override string Description => "Fiche d'un film / d'une série en fenêtre par-dessus la page, aperçu agrandi au survol des affiches (avec bande-annonce) et pastilles qualité (4K, HDR, Dolby Atmos, langues…) sur les pages de détails. Nécessite Jellyflix Core.";

    /// <summary>Ordre de chargement dans le bundle Jellyflix (Core = 0, Animations = 90).</summary>
    public int JellyflixOrder => 40;
}
