package utils

import "github.com/gofiber/fiber/v2"

// SuccessResponse returns a standardized success JSON response
func SuccessResponse(message string, data interface{}) fiber.Map {
	return fiber.Map{
		"success": true,
		"message": message,
		"data":    data,
	}
}

// ErrorResponse returns a standardized error JSON response
func ErrorResponse(message string, err error) fiber.Map {
	return fiber.Map{
		"success": false,
		"message": message,
		"error":   err,
	}
}
