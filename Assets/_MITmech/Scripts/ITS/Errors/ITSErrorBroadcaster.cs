using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ITSErrorBroadcaster : MonoBehaviour
{
    public ErrorObject errorObject;

    public void TriggerError()
    { errorObject.TriggerError(); }    
}
