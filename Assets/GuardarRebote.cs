using UnityEngine;
using System.Xml;

public class GuardarRebote : MonoBehaviour
{
    public pelot pelota;

    string path;

    void Start()
    {
        path = Application.dataPath + "/rebotes.xml";
    }

    public void Guardar()
    {
        XmlDocument documento = new XmlDocument();

        XmlElement raiz = documento.CreateElement("datos");
        documento.AppendChild(raiz);

        XmlElement rebotes = documento.CreateElement("rebotes");
        rebotes.InnerText = pelota.rebotes.ToString();

        raiz.AppendChild(rebotes);

        documento.Save(path);

        Debug.Log("Archivo guardado en: " + path);
    }

    public void Cargar()
    {
        if (System.IO.File.Exists(path))
        {
            XmlDocument documento = new XmlDocument();

            documento.Load(path);

            XmlNode nodo = documento.SelectSingleNode("/datos/rebotes");

            pelota.rebotes = int.Parse(nodo.InnerText);

            Debug.Log("Rebotes cargados: " + pelota.rebotes);
        }
    }
}