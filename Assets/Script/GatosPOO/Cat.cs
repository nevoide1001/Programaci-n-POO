using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    //Atributos de la clase Cat
    public string name;
    public Job job;
    private Universe _originUniverse;

    //Metodos de la clase Cat
    public void PerformJob()
    {
        Debug.Log($"{name} está trabajando como {job.title} y sufre un estrés de nivel {job.stressLevel}.");
    }

    public string GetUniverseInfo()
    {
        return $"Vengo de {_originUniverse.category}, donde {_originUniverse.physicalLaw}";
    }

    public void ChangeJob(Job newJob)
    {
        job = newJob;
        Debug.Log($"{name} ha cambiado de trabajo a {job.title}.");
    }
}
