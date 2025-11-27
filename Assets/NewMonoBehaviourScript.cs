using UnityEngine;
using System.IO;

public class NewMonoBehaviourScript : MonoBehaviour
{

    float[] jonnimode = new float[] {24, 0, 0, 0, 0, 1, 2, 3, 4, 5, 5, 5, 6.7f, 6.7f, 6.7f, 6.7f, 6.7f, 8, 8, 8, 9, 9, 10, 10};
    float[] normimode = new float[] {1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24};
    float[] randomed = new float[0]; // empty array

    bool jonnimodeOn = false;


    public GameObject kalenderbuttonprefab;
    public GameObject firstMenu;
    public GameObject giftMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstMenu.SetActive(true);
        giftMenu.SetActive(false);

        if(LoadData())
        {
            Debug.Log(string.Join(", ", randomed));
            MainPage();
        }
    }

    public void SetJonniMode(bool state)
    {
        jonnimodeOn = state;
        Debug.Log(state);
    }

    public void SetupData()
    {
        // Run first time initialization of days
        randomed = jonnimodeOn ? jonnimode : normimode;
        
        for (int i = randomed.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            float temp = randomed[i];
            randomed[i] = randomed[j];
            randomed[j] = temp;
        }

        SaveUtil.saveFloatArray("saved", randomed);
        MainPage();
    }

    bool LoadData()
    {
        var temp = SaveUtil.loadFloatArray("saved");
        if (temp == null) return false;

        randomed = temp;
        return true;
    }

    void MainPage()
    {
        firstMenu.SetActive(false);
        giftMenu.SetActive(true);

        foreach (Transform child in giftMenu.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 1; i <= 24; i++)
{
            int day = i;
            float km = randomed[i - 1];

            GameObject go = Instantiate(kalenderbuttonprefab);
            go.transform.SetParent(giftMenu.transform, false);
            go.GetComponent<KalenderButton>().Init(day, km);
        }
    }


    
}


public static class SaveUtil
{
    public static void saveFloatArray(string key, float[] arr)
    {
        var json = JsonUtility.ToJson(new wrapper { arr = arr });
        PlayerPrefs.SetString(key, json);
        PlayerPrefs.Save();
    }

    public static float[] loadFloatArray(string key)
    {
        if (!PlayerPrefs.HasKey(key)) return null;
        var json = PlayerPrefs.GetString(key);
        return JsonUtility.FromJson<wrapper>(json).arr;
    }

    [System.Serializable]
    class wrapper
    {
        public float[] arr;
    }
}