package main

import (
	"log"
	"os"

	"github.com/gofiber/fiber/v2"
	"github.com/gofiber/fiber/v2/middleware/logger"
	"github.com/pat530/01-fiber/config"
	"github.com/pat530/01-fiber/routes"
)

func main() {

	//new fiber instance
	app := fiber.New()

	// Initialize config
	configApp()

	//use logger middleware
	app.Use(logger.New(logger.Config{
		Format: "[${ip}:${port} ${status} - ${method} ${path}\n",
	}))

	//call the routes
	routes.SetupRoutes(app)

	// Get port from env
	port := os.Getenv("PORT")
	if port == "" {
		port = "3000"
	}

	// Start server
	log.Fatal(app.Listen(":" + port))

}

// configApp handles all configuration setup
func configApp() {
	// Connect the database from config package
	config.ConnectDB()
}
