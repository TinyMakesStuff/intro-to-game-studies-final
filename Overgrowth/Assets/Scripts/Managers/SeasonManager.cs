using UnityEngine;

public class SeasonManager : MonoBehaviour
{
    
    /*
     * to start, the assumption for season presets will be:
     * 0 spring
     * 1 summer
     * 2 fall
     * 3 winter
     * -1 undefefined
     * 
     * I want to leave room for other presets just in case we want rounds to be more gradient.
     */
    private int currSeason = -1;
    private void changeSeason(int season)
    {
        currSeason = season;
    }
    public int getSeason()
    {
        return currSeason;
    }
}
