public class Solution {
    public bool IsPalindrome(int x) {
        string texto = x.ToString();
    
        int inicio = 0;
        int fim = texto.Length - 1;
        
        while (inicio < fim)
        {
            // Se as pontas forem diferentes, não é palíndromo. Pode encerrar.
            if (texto[inicio] != texto[fim])
            {
                return false;
            }
            
            // Move os ponteiros para o centro
            inicio++;
            fim--;
        }
        
        // Se o loop terminou sem achar diferenças, é palíndromo.
        return true;
    }
}
