namespace vitesse__exo
{
class Program
    {
    static void Main(string[] args)
       {
        //variables
        double vitesse;
        //saisie par l'utilisateur 
        Console.WriteLine("entrez la vitesse : ");
        vitesse = Convert.ToDouble(Console.ReadLine());
         
         if(vitesse > 110)
            {
            Console.WriteLine("excès de vitesse, amende de 50000 FCFA");

            }

            else if(vitesse < 40)
            {
            Console.WriteLine("vitesse trop base, danger");
            }
            else
            {
            Console.WriteLine("vitesse correcte . Bonne route!!!");
            }
        }
    } 
}