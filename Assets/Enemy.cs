using System.Diagnostics.Tracing;
using NUnit.Framework.Constraints;
using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AIDestinationSetter aIDestinationSetter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Spieler ist im Wahrnehmungsbereich!");
            aIDestinationSetter.target = collision.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Spieler hat den Wahrnehmungsbereich verlassen!");
            aIDestinationSetter.target = null;
            
        }
    }

    
}
