#nullable enable
using System;
using System.IO;
using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Enumeration;
using GalacticShrine.Modele.Configuration.GsC;
using DonneesGsC = global::GalacticShrine.Configuration.DonneesGsC;
using GalacticShrine.Structure;

namespace GalacticShrine.Configuration.Apparence.Configuration {

	/**
	 * <summary>
	 *   [FR] Pont entre les options Apparence et le moteur GsC officiel fourni par GalacticShrine.Configuration.dll.
	 *   [EN] Bridge between Apparence options and the official GsC engine provided by GalacticShrine.Configuration.dll.
	 * </summary>
	 **/
	public static class ConfigurationApparence {

		private const string SectionApparence = "Apparence";
		private const string SectionBarreTitre = "Apparence::BarreTitre";
		private const string SectionBoutons = "Apparence::Boutons";

		public static OptionsApparence ChargerOuCreer(string Chemin) {
			if(!ExisteFichierGsC(Chemin)) {
				OptionsApparence Options = new();
				Sauvegarder(Chemin, Options);
				return Options;
			}

			return Charger(Chemin);
		}

		public static OptionsApparence Charger(string Chemin) {
			OptionsApparence Options = new();
			DonneesGsC Donnees = CreerMoteurGsC().Ouvrir(Chemin);

			SectionGsC? Apparence = ObtenirSection(Donnees, SectionApparence);
			SectionGsC? BarreTitre = ObtenirSection(Donnees, SectionBarreTitre) ?? ObtenirSection(Donnees, "BarreTitre");
			SectionGsC? Boutons = ObtenirSection(Donnees, SectionBoutons) ?? ObtenirSection(Donnees, "Boutons");

			LireString(Apparence, nameof(Options.NomDuTheme), Valeur => Options.NomDuTheme = Valeur);
			LireBool(Apparence, nameof(Options.AfficherBarreTitre), Valeur => Options.AfficherBarreTitre = Valeur);
			LireBool(Apparence, nameof(Options.CoinsArrondis), Valeur => Options.CoinsArrondis = Valeur);
			LireInt(Apparence, nameof(Options.SeuilAlphaCoinsArrondis), Valeur => Options.SeuilAlphaCoinsArrondis = Math.Clamp(Valeur, 0, 255));
			LireBool(Apparence, nameof(Options.UtiliserGripSombre), Valeur => Options.UtiliserGripSombre = Valeur);
			LireInt(Apparence, nameof(Options.MargeDroiteGripRedimensionnement), Valeur => Options.MargeDroiteGripRedimensionnement = Math.Max(0, Valeur));
			LireInt(Apparence, nameof(Options.MargeBasGripRedimensionnement), Valeur => Options.MargeBasGripRedimensionnement = Math.Max(0, Valeur));
			LireInt(Apparence, nameof(Options.TypeBarreTitre), Valeur => Options.TypeBarreTitre = Valeur);

			LireBool(BarreTitre, nameof(Options.AfficherTitreBarreTitre), Valeur => Options.AfficherTitreBarreTitre = Valeur);
			LireBool(BarreTitre, nameof(Options.AfficherIconeBarreTitre), Valeur => Options.AfficherIconeBarreTitre = Valeur);
			LireEnum<Cote>(BarreTitre, nameof(Options.PositionIconeBarreTitre), Valeur => Options.PositionIconeBarreTitre = Valeur);
			LireEnum<Alignement>(BarreTitre, nameof(Options.AlignementTitreBarreTitre), Valeur => Options.AlignementTitreBarreTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.MargeGaucheIconeTitre), Valeur => Options.MargeGaucheIconeTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.MargeDroiteIconeTitre), Valeur => Options.MargeDroiteIconeTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.MargeGaucheTitreBarreTitre), Valeur => Options.MargeGaucheTitreBarreTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.MargeDroiteTitreBarreTitre), Valeur => Options.MargeDroiteTitreBarreTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.TailleIconeTitre), Valeur => Options.TailleIconeTitre = Valeur);
			LireInt(BarreTitre, nameof(Options.DecalageVerticalTitre), Valeur => Options.DecalageVerticalTitre = Valeur);
			LireBool(BarreTitre, nameof(Options.AfficherOmbreTitreBarreTitre), Valeur => Options.AfficherOmbreTitreBarreTitre = Valeur);
			LireCouleur(BarreTitre, nameof(Options.CouleurTitreBarreTitre), Valeur => Options.CouleurTitreBarreTitre = Valeur);
			LireCouleur(BarreTitre, nameof(Options.CouleurOmbreTitreBarreTitre), Valeur => Options.CouleurOmbreTitreBarreTitre = Valeur);

			LireEnum<Cote>(Boutons, nameof(Options.PositionBoutonsBarreTitre), Valeur => Options.PositionBoutonsBarreTitre = Valeur);
			LireInt(Boutons, nameof(Options.MargeDroiteBoutons), Valeur => Options.MargeDroiteBoutons = Valeur);
			LireInt(Boutons, nameof(Options.MargeGaucheBoutons), Valeur => Options.MargeGaucheBoutons = Valeur);
			LireInt(Boutons, nameof(Options.MargeHautBoutons), Valeur => Options.MargeHautBoutons = Valeur);
			LireInt(Boutons, nameof(Options.EspacementBoutons), Valeur => Options.EspacementBoutons = Valeur);
			LireBool(Boutons, nameof(Options.AfficherBoutonFermer), Valeur => Options.AfficherBoutonFermer = Valeur);
			LireBool(Boutons, nameof(Options.AfficherBoutonReduire), Valeur => Options.AfficherBoutonReduire = Valeur);
			LireBool(Boutons, nameof(Options.AfficherBoutonAgrandirRestaurer), Valeur => Options.AfficherBoutonAgrandirRestaurer = Valeur);
			LireBool(Boutons, nameof(Options.ActiverBoutonFermer), Valeur => Options.ActiverBoutonFermer = Valeur);
			LireBool(Boutons, nameof(Options.ActiverBoutonReduire), Valeur => Options.ActiverBoutonReduire = Valeur);
			LireBool(Boutons, nameof(Options.ActiverBoutonAgrandirRestaurer), Valeur => Options.ActiverBoutonAgrandirRestaurer = Valeur);

			return Options;
		}

		public static void Sauvegarder(string Chemin, OptionsApparence Options) {
			string CheminEffectif = ResoudreCheminPourSauvegarde(Chemin);
			string? Dossier = Path.GetDirectoryName(CheminEffectif);

			if(!string.IsNullOrWhiteSpace(Dossier)) {
				Directory.CreateDirectory(Dossier);
			}

			DonneesGsC Donnees = CreerDonnees(Options);
			CreerMoteurGsC().Sauvegarder(CheminEffectif, Donnees);
		}

		private static DonneesGsC CreerDonnees(OptionsApparence Options) {
			DonneesGsC Donnees = new();

			SectionGsC Apparence = new(SectionApparence);
			AjouterChaine(Apparence, nameof(Options.NomDuTheme), Options.NomDuTheme);
			AjouterBooleen(Apparence, nameof(Options.AfficherBarreTitre), Options.AfficherBarreTitre);
			AjouterBooleen(Apparence, nameof(Options.CoinsArrondis), Options.CoinsArrondis);
			AjouterEntier(Apparence, nameof(Options.SeuilAlphaCoinsArrondis), Options.SeuilAlphaCoinsArrondis);
			AjouterBooleen(Apparence, nameof(Options.UtiliserGripSombre), Options.UtiliserGripSombre);
			AjouterEntier(Apparence, nameof(Options.MargeDroiteGripRedimensionnement), Options.MargeDroiteGripRedimensionnement);
			AjouterEntier(Apparence, nameof(Options.MargeBasGripRedimensionnement), Options.MargeBasGripRedimensionnement);
			AjouterEntier(Apparence, nameof(Options.TypeBarreTitre), Options.TypeBarreTitre);
			Donnees.AjouterSection(Apparence);

			SectionGsC BarreTitre = new("BarreTitre");
			AjouterBooleen(BarreTitre, nameof(Options.AfficherTitreBarreTitre), Options.AfficherTitreBarreTitre);
			AjouterBooleen(BarreTitre, nameof(Options.AfficherIconeBarreTitre), Options.AfficherIconeBarreTitre);
			AjouterChaine(BarreTitre, nameof(Options.PositionIconeBarreTitre), Options.PositionIconeBarreTitre.ToString());
			AjouterChaine(BarreTitre, nameof(Options.AlignementTitreBarreTitre), Options.AlignementTitreBarreTitre.ToString());
			AjouterEntier(BarreTitre, nameof(Options.MargeGaucheIconeTitre), Options.MargeGaucheIconeTitre);
			AjouterEntier(BarreTitre, nameof(Options.MargeDroiteIconeTitre), Options.MargeDroiteIconeTitre);
			AjouterEntier(BarreTitre, nameof(Options.MargeGaucheTitreBarreTitre), Options.MargeGaucheTitreBarreTitre);
			AjouterEntier(BarreTitre, nameof(Options.MargeDroiteTitreBarreTitre), Options.MargeDroiteTitreBarreTitre);
			AjouterEntier(BarreTitre, nameof(Options.TailleIconeTitre), Options.TailleIconeTitre);
			AjouterEntier(BarreTitre, nameof(Options.DecalageVerticalTitre), Options.DecalageVerticalTitre);
			AjouterBooleen(BarreTitre, nameof(Options.AfficherOmbreTitreBarreTitre), Options.AfficherOmbreTitreBarreTitre);
			AjouterChaine(BarreTitre, nameof(Options.CouleurTitreBarreTitre), Options.CouleurTitreBarreTitre.VersHex(true));
			AjouterChaine(BarreTitre, nameof(Options.CouleurOmbreTitreBarreTitre), Options.CouleurOmbreTitreBarreTitre.VersHex(true));
			Donnees.AjouterSectionParChemin(SectionBarreTitre, BarreTitre);

			SectionGsC Boutons = new("Boutons");
			AjouterChaine(Boutons, nameof(Options.PositionBoutonsBarreTitre), Options.PositionBoutonsBarreTitre.ToString());
			AjouterEntier(Boutons, nameof(Options.MargeDroiteBoutons), Options.MargeDroiteBoutons);
			AjouterEntier(Boutons, nameof(Options.MargeGaucheBoutons), Options.MargeGaucheBoutons);
			AjouterEntier(Boutons, nameof(Options.MargeHautBoutons), Options.MargeHautBoutons);
			AjouterEntier(Boutons, nameof(Options.EspacementBoutons), Options.EspacementBoutons);
			AjouterBooleen(Boutons, nameof(Options.AfficherBoutonFermer), Options.AfficherBoutonFermer);
			AjouterBooleen(Boutons, nameof(Options.AfficherBoutonReduire), Options.AfficherBoutonReduire);
			AjouterBooleen(Boutons, nameof(Options.AfficherBoutonAgrandirRestaurer), Options.AfficherBoutonAgrandirRestaurer);
			AjouterBooleen(Boutons, nameof(Options.ActiverBoutonFermer), Options.ActiverBoutonFermer);
			AjouterBooleen(Boutons, nameof(Options.ActiverBoutonReduire), Options.ActiverBoutonReduire);
			AjouterBooleen(Boutons, nameof(Options.ActiverBoutonAgrandirRestaurer), Options.ActiverBoutonAgrandirRestaurer);
			Donnees.AjouterSectionParChemin(SectionBoutons, Boutons);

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

		private static bool EssayerLireValeur(SectionGsC? Section, string Cle, out ValeurGsC Valeur) {
			Valeur = ValeurGsC.Nul;

			if(Section is null || !Section.Contient(Cle)) {
				return false;
			}

			Valeur = Section.ObtenirValeur(Cle);
			return true;
		}

		private static void LireString(SectionGsC? Section, string Cle, Action<string> Appliquer) {
			if(EssayerLireValeur(Section, Cle, out ValeurGsC Valeur)) {
				string Texte = Valeur.EnChaine();

				if(!string.IsNullOrWhiteSpace(Texte)) {
					Appliquer(Texte);
				}
			}
		}

		private static void LireBool(SectionGsC? Section, string Cle, Action<bool> Appliquer) {
			if(EssayerLireValeur(Section, Cle, out ValeurGsC Valeur)) {
				Appliquer(Valeur.EnBooleen());
			}
		}

		private static void LireInt(SectionGsC? Section, string Cle, Action<int> Appliquer) {
			if(EssayerLireValeur(Section, Cle, out ValeurGsC Valeur)) {
				long Entier = Valeur.EnEntier();
				Appliquer((int)Math.Clamp(Entier, int.MinValue, int.MaxValue));
			}
		}

		private static void LireEnum<TEnum>(SectionGsC? Section, string Cle, Action<TEnum> Appliquer) where TEnum : struct, Enum {
			if(EssayerLireValeur(Section, Cle, out ValeurGsC Valeur) && Enum.TryParse(Valeur.EnChaine(), true, out TEnum Resultat)) {
				Appliquer(Resultat);
			}
		}

		private static void LireCouleur(SectionGsC? Section, string Cle, Action<Couleur> Appliquer) {
			if(EssayerLireValeur(Section, Cle, out ValeurGsC Valeur) && Couleur.EssayerDepuisHex(Valeur.EnChaine(), out Couleur CouleurLue)) {
				Appliquer(CouleurLue);
			}
		}

		private static void AjouterChaine(SectionGsC Section, string Cle, string Valeur) => Section.Ajouter(Cle, ValeurGsC.DepuisChaine(Valeur));

		private static void AjouterBooleen(SectionGsC Section, string Cle, bool Valeur) => Section.Ajouter(Cle, ValeurGsC.DepuisBooleen(Valeur));

		private static void AjouterEntier(SectionGsC Section, string Cle, int Valeur) => Section.Ajouter(Cle, ValeurGsC.DepuisEntier(Valeur));
	}
}
