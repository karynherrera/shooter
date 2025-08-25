using UnityEngine;
using TMPro;
public class TargetFaltantes : MonoBehaviour
{
    public TextMeshProUGUI missingTarget;
    public targetCounter counter;

    void Update()
    {
        missingTarget.text = "Faltan: " + counter.cantidadTargets().ToString();
    }
}
