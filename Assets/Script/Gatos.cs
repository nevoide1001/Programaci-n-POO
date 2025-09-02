using System.Collections;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

public class Gatos : MonoBehaviour
{

    #region Clase Cat
    //Atributos de la clase Cat
    public class Cat
    {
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
    #endregion

    #region Clase Job
    //Atributos de la clase Job
    public class Job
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
    #endregion

    #region Clase Universe
    //Atributos de la clase Universe
    public class Universe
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
    #endregion
    
}