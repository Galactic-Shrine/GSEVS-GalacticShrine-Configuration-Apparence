#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using GalacticShrine.Apparence.Templates;
using GalacticShrine.Exceptions;
using GalacticShrine.Modele.Configuration.GsC;
using DonneesGsC = global::GalacticShrine.Configuration.DonneesGsC;
using GalacticShrine.Structure;

namespace GalacticShrine.Configuration.Apparence.Templates {

	/**
	 * <summary>
	 *   [FR] Pont entre TemplateApparence et le moteur GsC officiel fourni par GalacticShrine.Configuration.dll.
	 *   [EN] Bridge between TemplateApparence and the official GsC engine provided by GalacticShrine.Configuration.dll.
	 * </summary>
	 **/
	public static class TemplateApparenceGsC {

		private const string SectionApparence = "Apparence";
		private const string SectionCouleurs = "Couleurs";
		private const string SectionImages = "Images";

		public static TemplateApparence Charger(string Chemin) {
			if(string.IsNullOrWhiteSpace(Chemin)) {
				throw new GsArgumentException("Le chemin ne peut pas être vide.", nameof(Chemin));
			}

			if(!ExisteFichierGsC(Chemin)) {
				throw new GsFichierIntrouvableException("Le template Apparence est introuvable.", Chemin);
			}

			DonneesGsC Donnees = CreerMoteurGsC().Ouvrir(Chemin);
			TemplateApparence Template = new();

			LireApparence(Donnees, Template);
			LireCouleurs(Donnees, Template);
			LireImages(Donnees, Template);

			return Template;
		}

		public static TemplateApparence ChargerOuCreer(string Chemin) {
			if(!File.Exists(Chemin)) {
				TemplateApparence Template = CreerDefaut();
				Sauvegarder(Chemin, Template);
				return Template;
			}

			return Charger(Chemin);
		}

		public static void Sauvegarder(string Chemin, TemplateApparence Template) {
			if(Template is null) {
				throw new GsArgumentNulException(nameof(Template));
			}

			string CheminEffectif = ResoudreCheminPourSauvegarde(Chemin);
			string? Dossier = Path.GetDirectoryName(CheminEffectif);

			if(!string.IsNullOrWhiteSpace(Dossier)) {
				Directory.CreateDirectory(Dossier);
			}

			DonneesGsC Donnees = CreerDonnees(Template);
			CreerMoteurGsC().Sauvegarder(CheminEffectif, Donnees);
		}

		public static TemplateApparence CreerDefaut() {
			TemplateApparence Template = new() {
				Nom = "Sombre",
				Version = "1.0.0"
			};

			Template.DefinirCouleur("Fenetre.Fond", new Couleur(20, 20, 28));
			Template.DefinirCouleur("Fenetre.Bordure", new Couleur(48, 48, 64));
			Template.DefinirCouleur("BarreTitre.Titre", new Couleur(255, 255, 255));
			Template.DefinirCouleur("BarreTitre.OmbreTitre", new Couleur(0, 0, 0, 160));
			Template.DefinirCouleur("Accent.Principal", new Couleur(180, 0, 255));

			Template.DefinirImage("Logo.Principal", "Images/Logo.GsI");
			Template.DefinirImage("Fond.Fenetre", "Images/Fond.GsI");

			return Template;
		}

		private static void LireApparence(DonneesGsC Donnees, TemplateApparence Template) {
			SectionGsC? Apparence = ObtenirSection(Donnees, SectionApparence);

			if(Apparence is null) {
				return;
			}

			LireString(Apparence, nameof(Template.Nom), Valeur => Template.Nom = Valeur);
			LireString(Apparence, nameof(Template.Version), Valeur => Template.Version = Valeur);
		}

		private static void LireCouleurs(DonneesGsC Donnees, TemplateApparence Template) {
			SectionGsC? Couleurs = ObtenirSection(Donnees, SectionCouleurs);

			if(Couleurs is null) {
				return;
			}

			foreach(ProprieteGsC Propriete in Couleurs.Proprietes) {
				if(Couleur.EssayerDepuisHex(Propriete.Valeur.EnChaine(), out Couleur CouleurLue)) {
					Template.DefinirCouleur(Propriete.Cle, CouleurLue);
				}
			}
		}

		private static void LireImages(DonneesGsC Donnees, TemplateApparence Template) {
			SectionGsC? Images = ObtenirSection(Donnees, SectionImages);

			if(Images is null) {
				return;
			}

			foreach(ProprieteGsC Propriete in Images.Proprietes) {
				string Chemin = Propriete.Valeur.EnChaine();

				if(!string.IsNullOrWhiteSpace(Chemin)) {
					Template.DefinirImage(Propriete.Cle, Chemin);
				}
			}
		}

		private static DonneesGsC CreerDonnees(TemplateApparence Template) {
			DonneesGsC Donnees = new();

			SectionGsC Apparence = new(SectionApparence);
			AjouterChaine(Apparence, nameof(Template.Nom), Template.Nom);
			AjouterChaine(Apparence, nameof(Template.Version), Template.Version);
			Donnees.AjouterSection(Apparence);

			SectionGsC Couleurs = new(SectionCouleurs);

			foreach(KeyValuePair<string, Couleur> Entree in Template.Couleurs) {
				AjouterChaine(Couleurs, Entree.Key, Entree.Value.VersHex(true));
			}

			Donnees.AjouterSection(Couleurs);

			SectionGsC Images = new(SectionImages);

			foreach(KeyValuePair<string, string> Entree in Template.Images) {
				AjouterChaine(Images, Entree.Key, Entree.Value);
			}

			Donnees.AjouterSection(Images);

			return Donnees;
		}

		private static bool ExisteFichierGsC(string Chemin) {
			if(File.Exists(Chemin)) {
				return true;
			}

			return string.IsNullOrWhiteSpace(Path.GetExtension(Chemin)) && (File.Exists(Chemin + ".GsC") || File.Exists(Chemin + ".GsCc"));
		}

		private static string ResoudreCheminPourSauvegarde(string Chemin) {
			if(!string.IsNullOrWhiteSpace(Path.GetExtension(Chemin))) {
				return Chemin;
			}

			if(File.Exists(Chemin + ".GsC") || File.Exists(Chemin + ".GsCc")) {
				return Chemin;
			}

			return Chemin + ".GsC";
		}

		private static global::GalacticShrine.Configuration.GsC CreerMoteurGsC() => new();

		private static SectionGsC? ObtenirSection(DonneesGsC Donnees, string Chemin) => Donnees.ContientSection(Chemin) ? Donnees.ObtenirSection(Chemin) : null;

		private static void LireString(SectionGsC Section, string Cle, Action<string> Appliquer) {
			if(Section.Contient(Cle)) {
				string Valeur = Section.ObtenirValeur(Cle).EnChaine();

				if(!string.IsNullOrWhiteSpace(Valeur)) {
					Appliquer(Valeur);
				}
			}
		}

		private static void AjouterChaine(SectionGsC Section, string Cle, string Valeur) => Section.Ajouter(Cle, ValeurGsC.DepuisChaine(Valeur));
	}
}
