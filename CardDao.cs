using System;
using System.Collections.Generic;
using Npgsql;
using DarkTalesWebServer.Models;

namespace DarkTalesWebServer.DataAccess
{
    public class CardDao
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=darktales_db;Username=postgres;Password=admin";

        public List<Card> GetAllCards()
        {
            var cards = new List<Card>();

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, name, card_type, description, image_url, points FROM Cards", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cards.Add(new Card
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            CardType = reader.GetString(2),
                            Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            ImageUrl = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Points = reader.GetInt32(5)
                        });
                    }
                }
            }
            return cards;
        }
        public List<Card> SearchCards(string query)
        {
            var cards = new List<Card>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, name, card_type, description, image_url, points FROM Cards WHERE name ILIKE @query OR description ILIKE @query", conn))
                {
                    cmd.Parameters.AddWithValue("@query", $"%{query}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cards.Add(new Card
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                CardType = reader.GetString(2),
                                Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                ImageUrl = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Points = reader.GetInt32(5)
                            });
                        }
                    }
                }
            }
            return cards;
        }
        public void AddCard(Card card)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO Cards (name, card_type, description, image_url, points) VALUES (@name, @type, @desc, @img, @points)", conn))
                {
                    cmd.Parameters.AddWithValue("@name", card.Name);
                    cmd.Parameters.AddWithValue("@type", card.CardType);
                    cmd.Parameters.AddWithValue("@desc", card.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@img", card.ImageUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@points", card.Points);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCard(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM Cards WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
