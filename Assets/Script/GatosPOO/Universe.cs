using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Universe : MonoBehaviour
{
    public string category;
    public string physicalLaw;
    private int _chaosLevel; // Escala del 1 al 100

    //Metodos de la clase Universe
    public string DescribeUniverse()
    {
        return $"{category}: donde la regla principal es '{physicalLaw}' y el caos ronda los {_chaosLevel} puntos.";
    }

    public bool IsStable()
    {
        return _chaosLevel < 50;
    }
}
