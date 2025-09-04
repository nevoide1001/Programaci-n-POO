using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    //Atributos de la clase Cat
    public string catName;
    public Job job;
    public Universe _originUniverse;

    //Metodos de la clase Cat
    public void PerformJob()
    {
        Debug.Log($"{catName} está trabajando como {job.title}");
        Debug.Log(job.GetJobDescription()); 
        Debug.Log($"¿Es estresante? {job.IsStressful()}");
    }

    public void GetUniverseInfo()
    {
        Debug.Log($"{catName} viene de {_originUniverse.DescribeUniverse()}");
        Debug.Log($"¿Es estable? {_originUniverse.IsStable()}");
    }

    public void ChangeJob(Job newJob)
    {
        job = newJob;
        Debug.Log($"{catName} ha cambiado de trabajo a {job.title}.");
    }
}
