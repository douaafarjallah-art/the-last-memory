using System.Collections.Generic;
using UnityEngine;

// Base class of everything Nova can use with the E key.
public abstract class L1Interactable : MonoBehaviour
{
    public static List<L1Interactable> All = new List<L1Interactable>();

    public float range = 2.0f;

    public abstract string Prompt { get; }
    public abstract void Interact();
    public virtual bool CanInteract { get { return true; } }

    protected virtual void OnEnable()
    {
        All.Add(this);
    }

    protected virtual void OnDisable()
    {
        All.Remove(this);
    }
}
