using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatCreator : MonoBehaviour
{
    public Cat cat;
    public bool catCreator = false;
    public bool catDescribe = false;

        #region Arrays Name, Job y Universe

        // array de nombres de gatos
        string[] catNames = { "Mittens", "Whiskas", "Shadow", "Luna", "Hollow" };

        // arrays de trabajos
        string[] jobTitles = { "Cazador de Goblins", "Inspector de Whiskas", "Piloto de cajas de carton", "General del imperio de la gatunidad", "Caballero hueco" };
        int[] jobStressLevel = { 5, 2, 8, 6, 9 };
        string[] requiredSkills = { "Sigilo", "Olfato Agudo", "Licencia de cartones", "Liderazgo", "Resiliencia" };

        // arrays de universos
        string[] universeCategories = { "Cat Land", "Catstardew Valley", "CiverCat 40.000", "BladeCatners", "Hollow CatSong" };
        string[] universeLaw = { "El universo es un parque de atracciones con tematica gatuna", "En este universo tu abuelogato te deja una granja en herencia", "Un universo espacial futurista y distopico", "Universo de gatos tecno-magicos", "Universo perdido abandonado y vacio" };
        string[] chaosLevel = { "20", "30", "90", "70", "50" };

        #endregion

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        #region Crear Gato

        if (catCreator == true)
        {
            // Instanciar objetos Job y Universe si no existen
            if (cat == null)
                cat = this.gameObject.AddComponent<Cat>();

            if (cat.job == null)
                cat.job = this.gameObject.AddComponent<Job>();

            if (cat._originUniverse == null)
                cat._originUniverse = this.gameObject.AddComponent<Universe>();

            // Crear un gato con nombre nombre trabajo y universo aleatorios
            string randomCatName = catNames[Random.Range(0, catNames.Length)];

            string randomJobTitle = jobTitles[Random.Range(0, jobTitles.Length)];
            int randomJobStressLevel = jobStressLevel[Random.Range(0, jobStressLevel.Length)];
            string randomRequiredSkill = requiredSkills[Random.Range(0, requiredSkills.Length)];

            string randomUniverseCategory = universeCategories[Random.Range(0, universeCategories.Length)];
            string randomUniverseLaw = universeLaw[Random.Range(0, universeLaw.Length)];
            int randomChaosLevel = int.Parse(chaosLevel[Random.Range(0, chaosLevel.Length)]);

            // Asignar valores al gato
            cat.catName = randomCatName;
            cat.job.title = randomJobTitle;
            cat.job.stressLevel = randomJobStressLevel;
            cat.job._requiredSkill = randomRequiredSkill;
            cat._originUniverse.category = randomUniverseCategory;
            cat._originUniverse.physicalLaw = randomUniverseLaw;
            cat._originUniverse._chaosLevel = randomChaosLevel;
            
            catCreator = false;

        }

        #endregion

        #region Describir Gato
        
        if (catDescribe == true && cat != null)
        {
            cat.PerformJob();
            cat.GetUniverseInfo();
            
            catDescribe = false;
        }

        #endregion
    }
}
