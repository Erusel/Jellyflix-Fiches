/* Options de Jellyflix Fiches dans le panneau ⚙ (Jellyflix Core) */
(function () {
  var s = window.Jellyflix.settings;
  s.toggle({ key: "nf_pop", label: "Aperçu au survol", order: 30, reload: false });
  s.toggle({ key: "nf_modal", label: "Fiche en fenêtre (façon Netflix)", order: 40, reload: false });
  s.toggle({ key: "nf_trailers", label: "Bandes-annonces automatiques", order: 70, reload: false });
})();
