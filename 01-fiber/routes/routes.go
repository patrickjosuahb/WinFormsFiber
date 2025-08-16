package routes

import (
	"github.com/gofiber/fiber/v2"
	"github.com/pat530/01-fiber/controller"
)

func SetupRoutes(app *fiber.App) {

	//API endpoints
	api := app.Group("/api")
	{
		//Name endpoints
		api.Get("/names", controller.GetAllNames)
		api.Post("/names", controller.CreateName)
		api.Get("/names/:nameId", controller.GetName)
		api.Put("/names/:nameId", controller.UpdateName)
		api.Delete("/names/:nameId", controller.DeleteName)

		//Address endpoints
		api.Get("/address", controller.GetAllAddress)
		api.Post("/address", controller.CreateAddress)
		api.Get("/address/:addressId", controller.GetAddress)
		api.Put("/address/:addressId", controller.UpdateAddress)
		api.Delete("/address/:addressId", controller.DeleteAddress)
	}

}
