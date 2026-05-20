
using System.Numerics;

/// Recebe um array de inteiros e um valor alvo
/// Retorne os dois valores que correspondem aos indices desse array que, somados, produzem o valor alvo (target)
/// A partir do valor um, percorra todos os valores seguintes da lista e verifique se eles satisfazem a soma

int[] ex1 = twoSum([2,7,11,15], 9);
// int[] ex2 = twoSum([3,2,4], 6);
// int[] ex3 = twoSum([3,3], 6);

// 2 <= nums.length <= 104
// -109 <= nums[i] <= 109
// -109 <= target <= 109

/// Percorrer a lista a partir do indice 0, somar cada valor a partir do indice + 1 e caso nenhum some e produza target, somar o indice principal + 1
static int[] twoSum(int[] nums, int target)
{
    int[]? result = null;
    
    for (int i = 0; i < nums.Length; i++)
    {
        for (int indice = i + 1; indice < nums.Length; indice++)
        {
            if ((nums[i] + nums[indice]) == target)
            {
                result = [i, indice];
                return result;
            }
        }
    }

    return result ?? [];
}