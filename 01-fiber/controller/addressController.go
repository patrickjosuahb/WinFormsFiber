package controller

import (
	"github.com/gofiber/fiber/v2"
	"github.com/pat530/01-fiber/model"
	"github.com/pat530/01-fiber/services/address_service"
	"github.com/pat530/01-fiber/utils"
)

// Display all the address
func GetAllAddress(c *fiber.Ctx) error {
	// Call the service to get map list
	addressData, err := address_service.GetAllAddress()

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Failed to fetch Name list", err))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name list", addressData))
}

// Create a new address record
func CreateAddress(c *fiber.Ctx) error {

	var address model.Address

	if err := c.BodyParser(&address); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Invalid data", err))
	}

	if err := address_service.CreateAddress(&address); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(201).JSON(utils.SuccessResponse("Name added successfully", address))
}

// controller/addressController.go
func GetAddress(c *fiber.Ctx) error {
	addressId := c.Params("addressId")

	// Call service and get map
	addressData, err := address_service.GetAddress(addressId)

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name viewed successfully", addressData))
}

// Update a specific address record
func UpdateAddress(c *fiber.Ctx) error {
	addressId := c.Params("addressId")

	var updatedData model.Address

	if err := c.BodyParser(&updatedData); err != nil {
		return c.Status(400).JSON(utils.ErrorResponse("Invalid input", nil))
	}

	addressData, err := address_service.UpdateAddress(addressId, updatedData)
	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name updated successfully", addressData))
}

// Delete a specific address record
func DeleteAddress(c *fiber.Ctx) error {
	addressId := c.Params("addressId")

	// Call service and get map
	addressData, err := address_service.DeleteAddress(addressId)

	if err != nil {
		return c.Status(400).JSON(utils.ErrorResponse(err.Error(), nil))
	}

	return c.Status(200).JSON(utils.SuccessResponse("Name deleted successfully", addressData))
}
