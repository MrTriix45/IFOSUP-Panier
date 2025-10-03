// My Method Main __ panier_fruit __
static void panier_fruit(string[] panier)
{
    // Déclaration de ma variable boolean qui me permettra de recommencer
    bool retry = true;

    // Afficher Panier
    static void panier_afficher(string[] args)
    {
        int count = 0;
        if (args.Length == 0)
        {
            Console.WriteLine("Votre panier est vide, veuillez ajouter des fruits");
        }
        else
        {
            Console.WriteLine("Voici le contenu de votre panier : ");
            foreach (string panier in args)
            {
                Console.WriteLine($"{count} - {panier}");
                count++;
            }
        }
    }

    // Ajouter Panier
    static void panier_ajouter(ref string[] args, string my_fruit)
    {
        bool fruit_doublon = panier_rechercher(args, my_fruit);
        if (args.Length < 5)
        {
            if (fruit_doublon)
            {
                Console.WriteLine("He HAUT LES MAINS PEAU DE LAPIN, vous avez un doublon là");
            }
            else
            {
                Array.Resize(ref args, args.Length + 1);
                args[args.Length - 1] = my_fruit.ToUpper();
            }
        }
        else
        {
            Console.Write("\nVous avez atteint la limite de place dans votre panier");
        }
    }

    // Supprimer Panier
    static void panier_supprimer(ref string[] args, string my_fruit)
    {
        panier_afficher(args);
        int index_panier = Array.IndexOf(args, my_fruit.ToUpper());
        if (index_panier >= 0)
        {
            for (int i = index_panier; i < args.Length - 1; i++)
            {
                args[i] = args[i + 1];
            }
            Array.Resize(ref args, args.Length - 1);
        }
    }

    // Rechercher Panier
    static bool panier_rechercher(string[] args,  string my_fruit)
    {
        return Array.Exists(args, mot => mot == my_fruit.ToUpper());
    }

    // Initialisation de mon menu

    while (retry)
    {
        // INPUT Gestion menu
        Console.WriteLine("\n======================================================================");
        Console.WriteLine("Bienvenu dans la gestion de votre panier de fruit");
        Console.WriteLine("Veuillez sélectionner un chiffre pour commencer via le menu ci-dessous");
        Console.WriteLine("1. Ajouter un fruit");
        Console.WriteLine("2. Retirer un fruit");
        Console.WriteLine("3. Afficher votre panier de fruit");
        Console.WriteLine("4. Rechercher l'existence d'un fruit dans le panier");
        Console.WriteLine("5. Bye Bye l'amigo");
        Console.WriteLine("======================================================================\n");

        // OUTPUT User
        string out_user = Console.ReadLine();

        // CASE
        switch (out_user)
        {
            case "1":
                Console.WriteLine("Veuillez me dire le fruit que vous aimeriez bien ajouter ? :\n");
                string fruit_add = Console.ReadLine();
                panier_ajouter(ref panier, fruit_add);
                break;
            case "2":
                Console.WriteLine("Veuillez me dire le fruit que vous aimeriez bien ajouter ? :\n");
                string fruit_del = Console.ReadLine();
                panier_supprimer(ref panier, fruit_del);
                break;
            case "3":
                panier_afficher(panier);
                break;
            case "4":
                Console.WriteLine("Veuillez me dire le fruit que vous voulez rechercer dans votre panier ? :\n");
                string fruit_look = Console.ReadLine();
                bool france_gall = panier_rechercher(panier, fruit_look);
                if (france_gall)
                {
                    Console.WriteLine("He HAUT LES MAINS PEAU DE LAPIN, vous avez un doublon là");
                }
                break;
            case "5":
                Console.WriteLine("Bye Bye Amigo de la papaye");
                retry = false;
                break;
            default:
                Console.WriteLine("Vous n'avez pas rentrer un bon numéro, veuillez réssayer s'il vous plaît !");
                break;
        }
    }
}
string[] my_panier_ = new string[0];
panier_fruit(my_panier_);