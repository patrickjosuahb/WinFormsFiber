package controller

import (
	"github.com/gofiber/fiber/v2"
	"github.com/pat530/01-fiber/model"
	"github.com/pat530/01-fiber/services/name_service"
	"github.com/pat530/01-fiber/utils"
)

// Display all the names
func GetAllNames(c *fiber.Ctx) error {
	// Call the service to get map list
	nameData, err := name_service.GetAllNames()

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Failed to fetch Name list", err))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name list", nameData))
}

// Create a new name record
func CreateName(c *fiber.Ctx) error {

	var name model.Name

	if err := c.BodyParser(&name); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Invalid data", err))
	}

	if err := name_service.CreateName(&name); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(201).JSON(utils.SuccessResponse("Name added successfully", name))
}

// controller/nameController.go
func GetName(c *fiber.Ctx) error {
	nameId := c.Params("nameId")

	nameData, err := name_service.GetName(nameId)

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name viewed successfully", nameData))
}

// Update a specific name record
func UpdateName(c *fiber.Ctx) error {
	nameId := c.Params("nameId")

	var updatedData model.Name

	if err := c.BodyParser(&updatedData); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Invalid input", nil))
	}

	nameData, err := name_service.UpdateName(nameId, updatedData)
	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name updated successfully", nameData))
}

// Delete a specific name record
func DeleteName(c *fiber.Ctx) error {
	nameId := c.Params("nameId")

	// Call service and get map
	nameData, err := name_service.DeleteName(nameId)

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name deleted successfully", nameData))
}
