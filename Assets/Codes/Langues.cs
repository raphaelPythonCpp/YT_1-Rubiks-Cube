using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public partial class RubiksCubeHolder
{
    string[] lTextesMelange = { "Mélanger", "Scramble", "打乱" };
    string[] lTextesTestMelangeur = { "Test Mélangeur", "Test Scrambler", "打乱测试" };
    string[] lTextesSolve = { "Résoudre", "Solve", "还原" };
    string[] lTextesTestSolver = { "Test Résolveur", "Test Solver", "还原测试" };
    string[] lTextesMegaTestSolver = { "Méga Test Résolveur", "Mega Test Solver", "还原器综合测试" };
    string[][] lTextesBloc = {new string[] { "Pas de bloc en cours", "No block in progress", "当前没有动作序列" },
                              new string[] { "Entrée Clavier", "Keyboard Input", "键盘输入" },
                              new string[] { "Mélange", "Scramble", "打乱" },
                              new string[] { "Résolution", "Solve", "还原" },
                              new string[] { "mouvements réalisés", "moves done", "已完成动作" }};
    Dictionary<string, string[]> dicoNomsBlocs = new()
    {
        { "Centres", new[] { "Centres", "Centers", "中心块" } },
        { "Orientation Centre Blanc", new[] { "Orientation Centre Blanc", "White Center Orientation", "白色中心块定向" } },
        { "Face Blanche", new[] { "Face Blanche", "White Face", "白色面" } },
        { "Aretes", new[] { "Aretes", "Edges", "棱块" } },
        { "Croix Blanche", new[] { "Croix Blanche", "White Cross", "白色十字" } },
        { "F2L", new[] { "F2L", "F2L", "F2L" } },
        { "Croix Jaune", new[] { "Croix Jaune", "Yellow Cross", "黄色十字" } },
        { "Placement Aretes Jaune", new[] { "Placement Aretes Jaunes", "Yellow Edge Permutation", "黄色棱块定位" } },
        { "Placement Coins Jaunes", new[] { "Placement Coins Jaunes", "Yellow Corner Permutation", "黄色角块定位" } },
        { "Orientation Coins Jaunes", new[] { "Orientation Coins Jaunes", "Yellow Corner Orientation", "黄色角块定向" } },
        { "Orientation Cube", new[] { "Orientation Cube", "Cube Orientation", "魔方定向" } },
        { "Orientation Face Blanche", new[] { "Orientation Face Blanche", "White Face Orientation", "白色面定向" } },
        { "Orientation Cube Par Table", new[] { "Orientation Cube Par Table", "Cube Orientation By Table", "通过查表进行魔方定向" } },
        { "Solve Cube Par Table", new[] { "Résolution Cube Par Table", "Cube Solve By Table", "通过查表进行魔方求解" } },
        { "Chargement Table 2x2x2", new[] { "Chargement Table 2x2x2", "Loading 2x2x2 Table", "加载 2x2x2 查找表" } },
        { "Chargement Table 1x1x1", new[] { "Chargement Table 1x1x1", "Loading 1x1x1 Table", "加载 1x1x1 查找表" } },
        { "Création Table 2x2x2", new[] { "Création Table 2x2x2", "Creating 2x2x2 Table", "创建 2x2x2 查找表" } },
        { "Création Table 1x1x1", new[] { "Création Table 1x1x1", "Creating 1x1x1 Table", "创建 1x1x1 查找表" } }
    };

    string[] lTextesProchainMouvement = { "Prochain Mouvement (Entrée Clavier)", "Next Move (Keyboard Input)", "下一步（键盘输入）" };
    string[] lTextesProchainsMouvements = { "Prochains Mouvements", "Next Moves", "后续动作" };
    string[] lTextesDernierMouvement = { "Dernier Mouvement", "Last Move", "上一步" };
    float[] lXFlecheDernierMouvement = { 208, 40, -12.6f };
    float[] lXTexteDernierMouvement = { 993, 984, 1003 };

    string[][] lTextesFaces = { new string[] { "Avant", "Front", "前" },
                                new string[] { "Arrière", "Back", "后" },
                                new string[] { "Droite", "Right", "右" },
                                new string[] { "Gauche", "Left", "左" },
                                new string[] { "Haut", "Up", "上" },
                                new string[] { "Bas", "Down", "下" } };

    string FormatAmericain(int nb)
    {
        string resultat = "";
        while (nb > 0)
        {
            resultat = $"{nb % 1000}{(resultat == "" ? "" : ",")}{resultat}";
            nb /= 1000;
        }
        return resultat;
    }
    
    void CreerLangueSysteme()
    {
        if (langueSysteme != langueSystemeAvant)
        {
            MAJLangueSysteme();
        }
    }

    void MAJLangueSysteme()
    {
        MAJTexteMelange();
        MAJTexteTestMelangeur();
        MAJTexteSolve();
        MAJTexteTestSolver();
        MAJTexteMegaTestSolver();
        MAJTexteBloc(typeBloc:(lMouvementsAFaire2D.Count == 0 ? -1 : lMouvementsAFaire2D[0].typeBloc), nomBloc: (lMouvementsAFaire2D.Count == 0 ? "" : lMouvementsAFaire2D[0].nomBloc), iMouvement: iMouvementEnCours, nbMouvements: (lMouvementsAFaire2D.Count == 0 ? -1 : lMouvementsAFaire2D[0].lMouvements.Count));

        MAJTexteProchainMouvement();
        MAJTexteProchainsMouvements(changerJusteDebut:true);
        MAJTexteDernierMouvement();

        MAJTextesFacesHistogrammes();

        langueSystemeAvant = langueSysteme;
    }

    void MAJTexteMelange(string debut="", string fin="")
    {
        if (debut == "")
            debut = lTextesMelange[(int)langueSysteme];
        texteBoutonMelange.transform.GetComponent<TextMeshProUGUI>().text = $"{debut}{(fin == "" ? "" : $" : {fin}")}";
    }

    void MAJTexteTestMelangeur()
    {
        string texte = lTextesTestMelangeur[(int)langueSysteme];
        texteBoutonTestMelangeur.transform.GetComponent<TextMeshProUGUI>().text = texte;
    }

    void MAJTexteSolve(string debut="", string fin="")
    {
        if (debut == "")
            debut = lTextesSolve[(int)langueSysteme];
        texteBoutonSolve.transform.GetComponent<TextMeshProUGUI>().text = $"{debut}{(fin == "" ? "" : $" : {fin}")}";
    }

    void MAJTexteTestSolver()
    {
        string texte = lTextesTestSolver[(int)langueSysteme];
        texteBoutonTestSolver.transform.GetComponent<TextMeshProUGUI>().text = texte;
    }

    void MAJTexteMegaTestSolver()
    {
        string texte = lTextesMegaTestSolver[(int)langueSysteme];
        texteBoutonMegaTestSolver.transform.GetComponent<TextMeshProUGUI>().text = texte;
    }

    void MAJTexteBloc(int typeBloc = -1, string nomBloc="", int iMouvement = -1, int nbMouvements = -1, bool changerJusteDebut=false)
    {       
        if (changerJusteDebut)
            texteBloc.transform.GetComponent<TextMeshProUGUI>().text = texteBloc.transform.GetComponent<TextMeshProUGUI>().text.Replace(lTextesBloc[typeBloc + 1][(int)langueSystemeAvant], lTextesBloc[typeBloc + 1][(int)langueSysteme]);
        else
        {
            string debut = lTextesBloc[typeBloc + 1][(int)langueSysteme];
            string milieu = (nomBloc == ""|| !dicoNomsBlocs.ContainsKey(nomBloc) ? "" : $"({dicoNomsBlocs[nomBloc][(int)langueSysteme]})");
            if (!dicoNomsBlocs.ContainsKey(nomBloc) && nomBloc != "")
                Debug.LogWarning($"Le nom de bloc {nomBloc} ({nomBloc.Length})n'est pas présent dans le traducteur ! (typeBloc {typeBloc} nbM {nbMouvements} changerJusteDebut {changerJusteDebut})");
            string fin = (nbMouvements > 0 ? $"{FormatAmericain(iMouvement)}/{FormatAmericain(nbMouvements)} {lTextesBloc[4][(int)langueSysteme]} ({Math.Round(100 * iMouvement / (float)nbMouvements, 2):00.00}%)" : "");
            texteBloc.transform.GetComponent<TextMeshProUGUI>().text = $"{debut}{(milieu == "" ? "" : $" {milieu} ")}{(fin == "" ? "" : $" : {fin}")}";
        }
    }

    void MAJTexteProchainMouvement(string debut="", string fin = "")
    {
        if (debut == "")
            debut = lTextesProchainMouvement[(int)langueSysteme];
        texteProchainMouvement.transform.GetComponent<TextMeshProUGUI>().text = $"{debut} : {fin}";
    }

    void MAJTexteProchainsMouvements(string debut = "", string fin = "", bool changerJusteDebut=false)
    {
        if (changerJusteDebut)
            texteBloc.transform.GetComponent<TextMeshProUGUI>().text = texteBloc.transform.GetComponent<TextMeshProUGUI>().text.Replace(lTextesProchainsMouvements[(int)langueSystemeAvant], lTextesProchainsMouvements[(int)langueSysteme]);
        if (debut == "")
            debut = lTextesProchainsMouvements[(int)langueSysteme];
        texteProchainsMouvements.transform.GetComponent<TextMeshProUGUI>().text = $"{debut} : {fin}";
    }

    void MAJTexteDernierMouvement()
    {
        string texte = lTextesDernierMouvement[(int)langueSysteme];
        texteDernierMouvement.transform.GetComponent<TextMeshProUGUI>().text = texte;

        RectTransform rectTexte = texteDernierMouvement.GetComponent<RectTransform>();
        rectTexte.anchoredPosition = new Vector2(lXTexteDernierMouvement[(int)langueSysteme], rectTexte.anchoredPosition.y);

        RectTransform rectFleche = flecheDernierMouvement.GetComponent<RectTransform>();
        rectFleche.anchoredPosition = new Vector2(lXFlecheDernierMouvement[(int)langueSysteme], rectFleche.anchoredPosition.y);
    }

    void MAJTextesFacesHistogrammes()
    {
        for (int f=0; f<6; f++)
        {
            lTextesFacesHistogrammes[f].transform.GetComponent<TextMeshProUGUI>().text = lTextesFaces[f][(int)langueSysteme];
        }
    }
}
