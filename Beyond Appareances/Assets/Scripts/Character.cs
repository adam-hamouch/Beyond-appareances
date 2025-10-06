using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    #region Properties
    public GameObjectData ownedObject; 
    [HideInInspector] public bool isOwner = false;
    #endregion
}
