using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class winPanel : MonoBehaviour
{
    public TextMeshProUGUI resultado;
    public TextMeshProUGUI resultadoPast;

    private string dataCurrent;
    private string dataPast;
    void Start()
    {
        dataCurrent = PlayerPrefs.GetString("playerTime");
        dataPast = PlayerPrefs.GetString("pastPlayerTime");
        resultado.text = dataCurrent;
        resultadoPast.text = dataPast == "" ? "-- --" : dataPast;
    }

    public void again()
    {   
        PlayerPrefs.DeleteKey(dataCurrent);
        if (dataPast == "")
        {
            PlayerPrefs.SetString("pastPlayerTime", dataCurrent);
        }
        SceneManager.LoadScene("SampleScene");

    }

    public void salir()
    {
        Debug.Log("Saliendo...");
        PlayerPrefs.DeleteAll();
        Application.Quit();
    }

}
