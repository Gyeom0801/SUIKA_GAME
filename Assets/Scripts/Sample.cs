using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class Sample : MonoBehaviour
{
    public TMP_Text m_text_Sample;

    public GameObject m_prefab_Item;
    public GameObject m_curItem;

    public void Start()
    {
        m_text_Sample.text = "Hello World";
    }

    public void Test()
    {
        m_text_Sample.text = "버튼 클릭";

        if(m_curItem == null)
        {
            m_curItem = Instantiate(m_prefab_Item, Vector3.zero, Quaternion.identity);
        }
        else
        {
            Destroy(m_curItem);
        }
    }
}
