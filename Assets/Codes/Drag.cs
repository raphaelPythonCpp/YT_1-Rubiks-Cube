using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class RubiksCubeHolder
{
    bool dragEnCours = false;
    Vector2 positionSourisAvant;
    Quaternion rotationAvant;

    void CreerDrag()
    {
        if (dragEnCours)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Vector2 positionSouris = Mouse.current.position.ReadValue();
                Vector2 deplacement = (positionSouris - positionSourisAvant) * vitesseDrag;
                transform.Rotate(cameraVisuelle.transform.right, deplacement.y, Space.World);
                transform.Rotate(cameraVisuelle.transform.up, -deplacement.x, Space.World);
                positionSourisAvant = positionSouris;
            }
            else
                dragEnCours = false;
        }
        else if (Mouse.current.leftButton.isPressed)
        {
            dragEnCours = true;
            positionSourisAvant = Mouse.current.position.ReadValue();
            rotationAvant = transform.rotation;
        }
        else if (transform.rotation != Quaternion.identity)
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.identity, vitesseMouvements*Time.deltaTime);
    }
};