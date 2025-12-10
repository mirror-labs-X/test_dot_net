using System;
using System.Threading;
using System.Collections.Generic;

public class QuantumSessionManager
{
    private Dictionary<string, Session> activeSessions = new Dictionary<string, Session>();
    private Random rand = new Random();

    // Method to create and add a session to the server
    public void CreateSession(string userId)
    {
        var session = new Session
        {
            UserId = userId,
            SessionKey = GenerateSessionKey(),
            Expiration = DateTime.UtcNow.AddMinutes(10) // Session expires in 10 minutes
        };

        activeSessions[userId] = session;
    }

    // Vulnerable session update method
    public void UpdateSession(string userId)
    {
        if (activeSessions.ContainsKey(userId))
        {
            var session = activeSessions[userId];
            // Quantum access overrun: Simultaneous requests cause race condition
            if (DateTime.UtcNow > session.Expiration)
            {
                // Simulate timing conflict, session gets updated incorrectly
                session.SessionKey = GenerateSessionKey(); // Incorrectly reissued session key after expiration
            }
            else
            {
                // Regular session update logic (still prone to race conditions)
                session.SessionKey = GenerateSessionKey();
            }
        }
    }

    // Method that generates random session keys
    private string GenerateSessionKey()
    {
        return rand.Next(100000, 999999).ToString(); // Random 6-digit key
    }
}

public class Session
{
    public string UserId { get; set; }
    public string SessionKey { get; set; }
    public DateTime Expiration { get; set; }
}

