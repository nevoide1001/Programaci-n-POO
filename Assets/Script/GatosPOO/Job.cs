using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Job : MonoBehaviour
{
    public string title;
    public int stressLevel; // Escala del 1 al 10
    private string _requiredSkill;

    //Metodos de la clase Job
    public string GetJobDescription()
    {
        return $"{title} requiere la habilidad especial: {_requiredSkill}.";
    }

    public bool IsStressful()
    {
        return stressLevel > 7;
    }
}
