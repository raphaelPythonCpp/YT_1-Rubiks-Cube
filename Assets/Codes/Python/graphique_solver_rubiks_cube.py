import matplotlib.pyplot as plt
from matplotlib.widgets import Slider, Button, CheckButtons
from matplotlib.colors import LinearSegmentedColormap, Normalize
from matplotlib.cm import ScalarMappable
import numpy as np
import os

def limites(liste):
    vMin = np.min(liste)
    vMax = np.max(liste)
    bordure = 0.1*(vMax-vMin)
    return (vMin-bordure, vMax+bordure)

def liste_couleurs(liste):
    return [(max(0, 1-1.5*c), max(0, -2+3*c), 1-abs(1-2*c)) for c in liste]

def afficher(lChangements=[True, True, True, True, True]) :
    global courbeTheNbMouvements, courbeTheTempsSolve

    if (lChangements[0]):
        xScale, yScale = axeDt.get_xscale(), axeDt.get_yscale()
        axeDt.clear()
        axeDt.set_xscale(xScale)
        axeDt.set_yscale(yScale)
        n = len(dicoDt)
        for i, (nom, (lX, lY)) in enumerate(sorted(list(dicoDt.items()), key=lambda x : max(x[1][1]), reverse=True)):
            largeur = (dicoLargeurs[nom] if nom in dicoLargeurs.keys() else 0.5)
            c = np.random.randint(50, 150)/255
            couleur = (dicoNomsEtapes[nom] if nom in dicoNomsEtapes.keys() else (0, 0, 0) if nom == "Total" else (c, c, c))
            #couleur = (max(0, min(1, -0.75+2*c)), max(0, 1-1.5*c), 1-abs(1-2*c))
            if (len(lX) > 1):
                axeDt.plot(lX, lY, label=nom, color=couleur, linewidth=largeur)
            else:
                axeDt.scatter(lX, lY, label=nom, color=couleur, s=(largeur*10)**2, marker="*")
            #if (i == 0):
                #axeDt.fill_between(lX, lY, y2=0, color=couleur, alpha=0.2)
        #print(*[(nom, lDt[-1]) for nom, lDt in dicoDt.items()], sep='\n')
        axeDt.legend(fontsize=5.5, framealpha=0., ncols=np.ceil(len(dicoDt)/8), loc="upper center", bbox_to_anchor=(0.5, -0.05))

    if lChangements[1]:
        xScale, yScale = axeNbMouvements.get_xscale(), axeNbMouvements.get_yscale()
        axeNbMouvements.clear()
        axeNbMouvements.set_xscale(xScale)
        axeNbMouvements.set_yscale(yScale)
        lX = lDimensions1D
        lY = lNbMouvements1D
        axeNbMouvements.fill_between(lX, lY, y2=0, color=(0, 0, 1), alpha=0.1)
        axeNbMouvements.plot(lX, lY)
        axeNbMouvements.set_xlabel("Dimension")
        axeNbMouvements.set_ylabel("nbMouvements")
        facteurNbMouvements, puissanceNbMouvements = sliderFacteurNbMouvements.val, sliderPuissanceNbMouvements.val
        lYThe = np.exp(facteurNbMouvements) * lX**puissanceNbMouvements
        courbeTheNbMouvements, = axeNbMouvements.plot(lX, lYThe, "o--", label=f"{np.exp(facteurNbMouvements):.2f}*x^{puissanceNbMouvements:.2f}", color=(0, 0, 0), alpha=0.2)
        axeNbMouvements.legend()

    if lChangements[2]:
        xScale, yScale = axeTempsSolve.get_xscale(), axeTempsSolve.get_yscale()
        axeTempsSolve.clear()
        axeTempsSolve.set_xscale(xScale)
        axeTempsSolve.set_yscale(yScale)
        lX = lDimensions1D
        lY = lTempsSolve1D
        axeTempsSolve.fill_between(lX, lY, y2=0, color=(0, 0, 1), alpha=0.1)
        axeTempsSolve.plot(lX, lY)
        axeTempsSolve.set_xlabel("Dimension")
        axeTempsSolve.set_ylabel("Temps Solve (µs)")
        facteurTempsSolve, puissanceTempsSolve = sliderFacteurTempsSolve.val, sliderPuissanceTempsSolve.val
        lYThe = np.exp(facteurTempsSolve) * lX**puissanceTempsSolve
        courbeTheTempsSolve, = axeTempsSolve.plot(lX, lYThe, "o--", label=f"{np.exp(facteurTempsSolve):.2f}*x^{puissanceTempsSolve:.2f}", color=(0, 0, 0), alpha=0.2)
        axeTempsSolve.legend()

    iDimension = (0 if sliderDimension is None else int(sliderDimension.val))

    if lChangements[3]:
        xScale, yScale = axeDimensionNbMouvements.get_xscale(), axeDimensionNbMouvements.get_yscale()
        axeDimensionNbMouvements.clear()
        axeDimensionNbMouvements.set_xscale(xScale)
        axeDimensionNbMouvements.set_yscale(yScale)
        precision = int(sliderPrecisionNbMouvements.val)
        lNbMouvements, nbMouvementsMin = lNbMouvements2D[iDimension]
        lX = np.array([nbMouvementsMin + i+precision/2 for i in range(0, len(lNbMouvements), precision)])
        lY = np.array([np.sum(lNbMouvements[i:i+precision]) for i in range(0, len(lNbMouvements), precision)])
        yMin, yMax = np.min(lY), np.max(lY)
        lC = liste_couleurs([(y-yMin)/(yMax-yMin) for y in lY])
        axeDimensionNbMouvements.bar(lX, lY, color=lC, width=precision)
        axeDimensionNbMouvements.set_xlabel("nbMouvements")
        axeDimensionNbMouvements.set_ylabel("nbSolves")

    if lChangements[4]:
        xScale, yScale = axeDimensionTempsSolve.get_xscale(), axeDimensionTempsSolve.get_yscale()
        axeDimensionTempsSolve.clear()
        axeDimensionTempsSolve.set_xscale(xScale)
        axeDimensionTempsSolve.set_yscale(yScale)
        precision = int(sliderPrecisionTempsSolve.val)
        lTempsSolve, tempsMin, dt = lTempsSolve2D[iDimension]
        lX = np.array([tempsMin+(i+precision/2)*dt for i in range(0, len(lTempsSolve), precision)])
        lY = np.array([np.sum(lTempsSolve[i:i+precision]) for i in range(0, len(lTempsSolve), precision)])
        yMin, yMax = np.min(lY), np.max(lY)
        lC = liste_couleurs([(y-yMin)/(yMax-yMin) for y in lY])
        axeDimensionTempsSolve.bar(lX, lY, color=lC, width=precision*dt)
        axeDimensionTempsSolve.set_xlabel("Temps Solve (µs)")
        axeDimensionTempsSolve.set_ylabel("nbSolves")

    fig.canvas.draw_idle()

def changer_dimension(_):
    global sliderPrecisionNbMouvements, sliderPrecisionTempsSolve
    iDimension = (0 if sliderDimension is None else int(sliderDimension.val))

    axeSliderPrecisionNbMouvements.clear()
    lNbMouvements, nbMouvementsMin = lNbMouvements2D[iDimension]
    deltaNbMouvements = len(lNbMouvements)
    sliderPrecisionNbMouvements = Slider(axeSliderPrecisionNbMouvements, "Precision", valmin=max(1, round(deltaNbMouvements/100)), valmax=deltaNbMouvements, valstep=max(1, round(deltaNbMouvements/100)), initcolor='none')
    sliderPrecisionNbMouvements.on_changed(changer_precision_nb_mouvements)

    axeSliderPrecisionTempsSolve.clear()
    lTempsSolve, tempsMin, dt = lTempsSolve2D[iDimension]
    deltaTempsSolve = len(lTempsSolve)
    sliderPrecisionTempsSolve = Slider(axeSliderPrecisionTempsSolve, "Precision", valmin=max(1, round(deltaTempsSolve/200)), valmax=deltaTempsSolve, valstep=max(1, round(deltaTempsSolve/100)), initcolor='none')
    sliderPrecisionTempsSolve.on_changed(changer_precision_temps_solve)

    afficher([False, False, False, True, True])

def changer_precision_nb_mouvements(_):
    afficher([False, False, False, True, False])

def changer_precision_temps_solve(_):
    afficher([False, False, False, False, True])

def changer_echelle_dt(_):
    global typeEchelleDt
    typeEchelleDt = 1-typeEchelleDt
    if (typeEchelleDt == 0):
        axeDt.set_xscale("linear")
        axeDt.set_yscale("linear")
    else :
        axeDt.set_xscale("log")
        axeDt.set_yscale("log")
    fig.canvas.draw_idle()

def changer_echelle_nb_mouvements(_):
    global typeEchelleNbMouvements
    typeEchelleNbMouvements = 1-typeEchelleNbMouvements
    if (typeEchelleNbMouvements == 0):
        axeNbMouvements.set_xscale("linear")
        axeNbMouvements.set_yscale("linear")
    else :
        axeNbMouvements.set_xscale("log")
        axeNbMouvements.set_yscale("log")
    fig.canvas.draw_idle()

def changer_echelle_temps_solve(_):
    global typeEchelleTempsSolve
    typeEchelleTempsSolve = 1-typeEchelleTempsSolve
    if (typeEchelleTempsSolve == 0):
        axeTempsSolve.set_xscale("linear")
        axeTempsSolve.set_yscale("linear")
    else :
        axeTempsSolve.set_xscale("log")
        axeTempsSolve.set_yscale("log")
    fig.canvas.draw_idle()

def changer_echelle_dimension_nb_mouvements(_):
    global typeEchelleDimensionNbMouvements
    typeEchelleDimensionNbMouvements = 1-typeEchelleDimensionNbMouvements
    if (typeEchelleDimensionNbMouvements == 0):
        axeDimensionNbMouvements.set_xscale("linear")
        axeDimensionNbMouvements.set_yscale("linear")
    else :
        axeDimensionNbMouvements.set_xscale("log")
        axeDimensionNbMouvements.set_yscale("log")
    fig.canvas.draw_idle()

def changer_echelle_dimension_temps_solve(_):
    global typeEchelleDimensionTempsSolve
    typeEchelleDimensionTempsSolve = 1-typeEchelleDimensionTempsSolve
    if (typeEchelleDimensionTempsSolve == 0):
        axeDimensionTempsSolve.set_xscale("log")
        axeDimensionTempsSolve.set_yscale("linear")
    else :
        axeDimensionTempsSolve.set_xscale("log")
        axeDimensionTempsSolve.set_yscale("log")
    fig.canvas.draw_idle()

def changer_courbe_theorique_nb_mouvements(_):
    facteurNbMouvements, puissanceNbMouvements = sliderFacteurNbMouvements.val, sliderPuissanceNbMouvements.val
    lYThe = np.exp(facteurNbMouvements) * lDimensions1D**puissanceNbMouvements
    courbeTheNbMouvements.set_ydata(lYThe)
    courbeTheNbMouvements.set_label(f"{np.exp(facteurNbMouvements):.2f}*x^{puissanceNbMouvements:.2f}")
    axeNbMouvements.legend()
    fig.canvas.draw_idle()

def changer_courbe_theorique_temps_solve(_):
    facteurTempsSolve, puissanceTempsSolve = sliderFacteurTempsSolve.val, sliderPuissanceTempsSolve.val
    lYThe = np.exp(facteurTempsSolve) * lDimensions1D**puissanceTempsSolve
    courbeTheTempsSolve.set_ydata(lYThe)
    courbeTheTempsSolve.set_label(f"{np.exp(facteurTempsSolve):.2f}*x^{puissanceTempsSolve:.2f}")
    axeTempsSolve.legend()
    fig.canvas.draw_idle()

with open("D:\\Premiere_to_Terminale\\Programmation\\Rubiks Cube\\lResultatsSolver.txt", 'r') as fichier:
    lResSolver = eval(fichier.read()) #[[dim, lNbMouvements, lTempsSolve], [dim2, lNbMouvements2, lTempsSolve2], ...]
lDimensions1D = np.array([dimension for dimension, lNbMouvements, lTempsSolve, lDt in lResSolver])
debut = 1 if len(lResSolver[0][1]) > 1 else 0
listeLNbMouvements = [np.array(lNbMouvements[debut:]) for dimension, lNbMouvements, lTempsSolve, lDt in lResSolver]
listeLTempsSolve = [np.array(lTempsSolve[debut:]) for dimension, lNbMouvements, lTempsSolve, lDt in lResSolver]
listeLDt = [lDt for dimension, lNbMouvements, lTempsSolve, lDt in lResSolver]

dicoDt = {} # { nom : [lX, lY]}
for iD, lDt in enumerate(listeLDt):
    for nom, dt in lDt:
        if nom not in dicoDt:
            dicoDt[nom] = [[], []] 
        dicoDt[nom][0].append(lDimensions1D[iD])
        dicoDt[nom][1].append(dt)
lDimensions1DFull = np.zeros(np.max(lDimensions1D)-np.min(lDimensions1D)+1)
lNbMouvements2D = [(np.zeros(np.max(lNbMouvements)-np.min(lNbMouvements)+1), np.min(lNbMouvements)) for lNbMouvements in listeLNbMouvements]
lNbMouvements1D = np.array([np.mean(lNbMouvements) for lNbMouvements in listeLNbMouvements])
nbTempsMax = 1000
lTempsSolve2D = [(np.zeros(min(np.max(lTempsSolve)-np.min(lTempsSolve)+1, nbTempsMax)), np.min(lTempsSolve), max(1, np.ceil((np.max(lTempsSolve)-np.min(lTempsSolve)+1)/nbTempsMax))) for lTempsSolve in listeLTempsSolve]
lTempsSolve1D = np.array([np.mean(lTempsSolve) for lTempsSolve in listeLTempsSolve])
for i, (dimension, lNbMouvements, lTempsSolve) in enumerate(zip(lDimensions1D, listeLNbMouvements, listeLTempsSolve)):
    lDimensions1DFull[dimension-np.min(lDimensions1D)] += 1

    nbMouvementsMin, nbMouvementsMax = np.min(lNbMouvements), np.max(lNbMouvements)
    for nbMouvements in lNbMouvements:
        lNbMouvements2D[i][0][nbMouvements-nbMouvementsMin] += 1

    tempsMin, tempsMax = np.min(lTempsSolve), np.max(lTempsSolve)
    dt = max(1, np.ceil((tempsMax-tempsMin+1)/nbTempsMax))
    for temps in lTempsSolve:
        lTempsSolve2D[i][0][int((temps-tempsMin)/dt)] += 1
fig = plt.figure()
fig.suptitle(f"Graphique du Mega Solver Rubik\'s Cube (dimensions {np.min(lDimensions1D)} ➼ {np.max(lDimensions1D)} avec {len(listeLNbMouvements[-1])} solves / dim au min)", fontsize=14, fontweight="bold", fontstyle="italic")

axeDt = plt.axes([0.05, 0.2, 0.275, 0.7])
axeNbMouvements = plt.axes([0.4, 0.625, 0.25, 0.275])
axeTempsSolve = plt.axes([0.4, 0.2, 0.25, 0.275])
axeDimensionNbMouvements = plt.axes([0.725, 0.625, 0.25, 0.275])
axeDimensionTempsSolve = plt.axes([0.725, 0.2, 0.25, 0.275])

boutonEchelleDt = Button(axeDt, "", color=(1, 1, 1), hovercolor=(0.8, 0.8, 0.8))
boutonEchelleDt.on_clicked(changer_echelle_dt)
typeEchelleDt = 1
boutonEchelleNbMouvements = Button(axeNbMouvements, "", color=(1, 1, 1), hovercolor=(0.8, 0.8, 0.8))
boutonEchelleNbMouvements.on_clicked(changer_echelle_nb_mouvements)
typeEchelleNbMouvements = 1
boutonEchelleTempsSolve = Button(axeTempsSolve, "", color=(1, 1, 1), hovercolor=(0.8, 0.8, 0.8))
boutonEchelleTempsSolve.on_clicked(changer_echelle_temps_solve)
typeEchelleTempsSolve = 1
boutonEchelleDimensionNbMouvements = Button(axeDimensionNbMouvements, "", color=(1, 1, 1), hovercolor=(0.8, 0.8, 0.8))
boutonEchelleDimensionNbMouvements.on_clicked(changer_echelle_dimension_nb_mouvements)
typeEchelleDimensionNbMouvements = 1
boutonEchelleDimensionTempsSolve = Button(axeDimensionTempsSolve, "", color=(1, 1, 1), hovercolor=(0.8, 0.8, 0.8))
boutonEchelleDimensionTempsSolve.on_clicked(changer_echelle_dimension_temps_solve)
typeEchelleDimensionTempsSolve = 1

axeSliderDimension = plt.axes([0.7625, 0.025, 0.2, 0.02])
if (len(lDimensions1D) == 1):
    sliderDimension = None
else :
    sliderDimension = Slider(axeSliderDimension, "iDimension", valmin=0, valmax=len(lDimensions1D)-1, valstep=1, valinit=len(lDimensions1D)//2, initcolor='none')
    sliderDimension.on_changed(changer_dimension)

masque = (lDimensions1D > 0) & (lNbMouvements1D > 0)
puissance, facteur = np.polyfit(np.log(lDimensions1D[masque]), np.log(lNbMouvements1D[masque]), 1)
axeSliderFacteurNbMouvements = plt.axes([0.45, 0.535, 0.175, 0.02])
sliderFacteurNbMouvements = Slider(axeSliderFacteurNbMouvements, "Facteur", valmin=0, valmax=15, valstep=0.1, valinit=facteur, initcolor='none')
sliderFacteurNbMouvements.on_changed(changer_courbe_theorique_nb_mouvements)
axeSliderPuissanceNbMouvements = plt.axes([0.45, 0.505, 0.175, 0.02])
sliderPuissanceNbMouvements = Slider(axeSliderPuissanceNbMouvements, "Puissance", valmin=1, valmax=10, valstep=0.1, valinit=puissance, initcolor='none')
sliderPuissanceNbMouvements.on_changed(changer_courbe_theorique_nb_mouvements)

masque = (lDimensions1D > 0) & (lTempsSolve1D > 0)
puissance, facteur = np.polyfit(np.log(lDimensions1D[masque]), np.log(lTempsSolve1D[masque]), 1)
axeSliderFacteurTempsSolve = plt.axes([0.45, 0.1, 0.175, 0.02])
sliderFacteurTempsSolve = Slider(axeSliderFacteurTempsSolve, "Facteur", valmin=-5, valmax=15, valstep=0.1, valinit=facteur, initcolor='none')
sliderFacteurTempsSolve.on_changed(changer_courbe_theorique_temps_solve)
axeSliderPuissanceTempsSolve = plt.axes([0.45, 0.07, 0.175, 0.02])
sliderPuissanceTempsSolve = Slider(axeSliderPuissanceTempsSolve, "Puissance", valmin=1, valmax=10, valstep=0.1, valinit=puissance, initcolor='none')
sliderPuissanceTempsSolve.on_changed(changer_courbe_theorique_temps_solve)

axeSliderPrecisionNbMouvements = plt.axes([0.7625, 0.525, 0.2, 0.02])
axeSliderPrecisionTempsSolve = plt.axes([0.7625, 0.1, 0.2, 0.02])

dicoNomsEtapes0 = { "1x1x1" : set(["Création Table 1x1x1", "Chargement Table 1x1x1", "Orientation Cube Par Table", "Creation Mouvements", "Orientation Face Blanche", "Orientation Cube"]),
                    "2x2x2" : set(["Création Table 2x2x2", "Chargement Table 2x2x2", "Orientation Cube Par Table", "Solve Cube Par Table", "Creation Mouvements", "Face Blanche", "Orientation Centre Blanc", "Orientation Coins Jaunes", "Placement Coins Jaunes", "Orientation Cube"]),
                    "3x3x3" : set(["Creation Mouvements", "Orientation Centre Blanc", "Croix Blanche", "Face Blanche", "F2L", "Croix Jaune", "Placement Aretes Jaune", "Placement Coins Jaunes", "Orientation Coins Jaunes", "Orientation Cube"]),
                    "nxnxn" : set(["Creation Mouvements", "Orientation Centre Blanc", "Croix Blanche", "Face Blanche", "F2L", "Croix Jaune", "Placement Aretes Jaune", "Placement Coins Jaunes", "Orientation Coins Jaunes", "Orientation Cube", "Centres", "Aretes"])}
dicoCouleursCle = { 0b0001 : (0, 1, 0),
                    0b0011 : (0, 1, 1),
                    0b0100 : (1, 0, 0.5),
                    0b0111 : (0.5, 0.5, 1),
                    0b1000 : (1, 0, 0),
                    0b1100 : (1, 0, 1),
                    0b1111 : (0, 0, 0)}
dicoLargeurs = { "Total" : 6,
                 "Solve" : 3,
                 "Centres" : 4,
                 "Aretes" : 4,
                 "Mouvements Solve" : 3,
                 "Creation" : 3}
sNomsEtapes = set()
for dim, lNomsEtapes0 in dicoNomsEtapes0.items():
    sNomsEtapes.update(lNomsEtapes0)
dicoNomsEtapes = {}
for nom in sNomsEtapes:
    estDans111 = (nom in dicoNomsEtapes0["1x1x1"])
    estDans222 = (nom in dicoNomsEtapes0["2x2x2"])
    estDans333 = (nom in dicoNomsEtapes0["3x3x3"])
    estDansNNN = (nom in dicoNomsEtapes0["nxnxn"])
    cle = (estDans111 << 3) | (estDans222 << 2) | (estDans333 << 1) | (estDansNNN)
    dicoNomsEtapes[nom] = dicoCouleursCle[cle]

changer_dimension(None)
afficher()
changer_echelle_dimension_nb_mouvements(None)
changer_echelle_dimension_temps_solve(None)
changer_echelle_dt(None)
changer_echelle_nb_mouvements(None)
changer_echelle_temps_solve(None)

plt.show()