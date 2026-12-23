using System.Collections.Generic;
using UnityEngine;

public class BotController : MonoBehaviour
{
    [SerializeField] private List<RepairBotAI> _bots = new List<RepairBotAI>();

    private void OnEnable() => GameEvent.OnStatusChanged += DistributeTask;
    private void OnDisable() => GameEvent.OnStatusChanged -= DistributeTask;

    private void DistributeTask(Vector3 targetPos)
    {
        if (_bots.Count == 0) return;

        RepairBotAI selectedBot = null;

        // 1. Önce BOÞTA olan botlar arasýndan hedefe EN YAKIN olaný seç
        float closestDist = float.MaxValue;
        foreach (var bot in _bots)
        {
            if (bot != null && !bot.IsBusy)
            {
                float dist = Vector3.Distance(bot.transform.position, targetPos);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    selectedBot = bot;
                }
            }
        }

        // 2. Ýki bot da meþgulse, kuyruðunda EN AZ ÝÞ olan bota görevi ver
        if (selectedBot == null)
        {
            int lowestTaskCount = int.MaxValue;
            foreach (var bot in _bots)
            {
                if (bot != null && bot.PendingTaskCount < lowestTaskCount)
                {
                    lowestTaskCount = bot.PendingTaskCount;
                    selectedBot = bot;
                }
            }
        }

        // Seçilen bota görevi ata
        if (selectedBot != null)
        {
            selectedBot.AssignTask(targetPos);
        }
    }
    
}
