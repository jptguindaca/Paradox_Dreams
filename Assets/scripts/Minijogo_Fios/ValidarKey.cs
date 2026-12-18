using System.Collections.Generic;
using UnityEngine;

public class ValidarKey : MonoBehaviour
{
    private int contadorChave = 0;
    private readonly HashSet<int> chavesProcessadas = new HashSet<int>();
    private int layerItens;

    void Awake()
    {
        layerItens = LayerMask.NameToLayer("itens");
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject itemRoot = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (itemRoot.layer != layerItens && other.gameObject.layer != layerItens)
            return;

        int id = itemRoot.GetInstanceID();
        if (chavesProcessadas.Contains(id))
            return;

        chavesProcessadas.Add(id);
        contadorChave++;

        Debug.Log("Chave: " + contadorChave);
        Destroy(itemRoot);

        VerificarWin();
    }

    public void VerificarWin()
    {
        if (contadorChave == 2)
        {
            _GameManager.Instance.OnWirePuzzleCompleted();//vem a esta script meter o qie acontece, ou apenas substitui diretamente ai;
        }
    }

}
