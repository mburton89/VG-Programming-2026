using System.Collections.Generic;
using UnityEngine;

public class TrainManager : MonoBehaviour
{
    public List<TrainMovement> Trains;

    private void Update()
    {
        CheckTrainSchedule();
    }

    public void CheckTrainSchedule()
    {
        foreach (var tr in Trains)
        {
            Debug.Log("Start of " + tr + " cycle");
            foreach (var tr2 in Trains)
            {
                Debug.Log(tr + " looks at " + tr2);
                if (tr == tr2)
                {
                    //Catches the train looking at self
                    Debug.Log("train looked at self");
                }
                else if (tr.Stops[tr.currentStopId] == tr2.Stops[tr2.currentStopId] && tr.CheckIfReadyToMove())
                {
                    //Catches trains going to hit
                    Debug.Log(tr + " and " + tr2 + " have the same stop");
                    tr2.ReadyToMove(false);
                }
                else if (!tr.CheckIfReadyToMove())
                {
                    //Catches all trains that are not moveing
                    Debug.Log(tr + " not moving");
                }
                else
                {
                    //Catches trains that are not conflicting
                    Debug.Log(tr + " and " + tr2 + " are not conflicting");
                }
                
                Debug.Log("End of " + tr + " looking at " + tr2);
            }
            Debug.Log("End of " + tr + " cycle");
        }
    }
}
