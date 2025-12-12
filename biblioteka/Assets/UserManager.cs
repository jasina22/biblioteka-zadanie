using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class UserManager : MonoBehaviour
{
    [System.Serializable]
    public class User
    {
        public string name;

        public User(string name)
        {
            this.name = name;
        }
    }

    // Lista u¿ytkowników
    public List<User> users = new List<User>()
    {
        new User("Adam"),
        new User("Ewa"),
        new User("Kamil")
    };

    // Referencje do UI
    public TMP_InputField inputAddUser;
    public TMP_InputField inputRemoveUser;
    public TextMeshProUGUI userListText;

    private void Start()
    {
        ShowUsers();
    }

    // Wypisywanie listy u¿ytkowników
    public void ShowUsers()
    {
        userListText.text = "Lista u¿ytkowników:\n";

        for (int i = 0; i < users.Count; i++)
        {
            userListText.text += $"{i + 1}. {users[i].name}\n";
        }
    }

    // WYWO£YWANE Z PRZYCISKU
    public void AddUser_UI()
    {
        string name = inputAddUser.text;

        if (string.IsNullOrWhiteSpace(name))
            return;

        users.Add(new User(name));
        inputAddUser.text = "";

        ShowUsers();
    }


    // WYWO£YWANE Z PRZYCISKU
    public void RemoveUser_UI()
    {
        if (!int.TryParse(inputRemoveUser.text, out int number))
            return;

        int index = number - 1;

        if (index < 0 || index >= users.Count)
            return;

        users.RemoveAt(index);
        inputRemoveUser.text = "";

        ShowUsers();
    }
}