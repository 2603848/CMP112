using UnityEngine;

public static class Helpers
{
    // checks if a given Animator has a parameter
    // why Animator.parameters isn't implemented as a dictionary I don't know
    public static bool HasParameter(this Animator a, string paramName)
    {
        for (int i = 0; i < a.parameters.Length; i++)
        {
            if (a.parameters[i].name == paramName)
                return true;
        }
        return false;
    }
}
