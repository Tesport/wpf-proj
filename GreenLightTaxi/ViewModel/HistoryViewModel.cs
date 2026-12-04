using System.Collections.Generic;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class HistoryViewModel
    {
        private readonly HistoryService historyService = new HistoryService();

        public List<TripData> GetHistory()
        {
            return historyService.GetHistory();
        }
    }
}