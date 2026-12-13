import os
dossierInput = "d:\\Premiere_to_Terminale\\Programmation\\Rubiks Cube\\Assets\\Codes"
dossierOutPut = "d:\\Premiere_to_Terminale\\Programmation\\Rubiks Cube"

grosCode = ""

for fichier0 in os.listdir(dossierInput):
    if not fichier0.endswith(".cs"):
        continue

    cheminFichier0 = os.path.join(dossierInput, fichier0)

    with open(cheminFichier0, "r", encoding="utf-8") as fichier:
        grosCode += fichier.read()

with open(os.path.join(dossierOutPut, "grosCode.txt"), 'w', encoding="utf-8") as fichier:
    fichier.write(grosCode)