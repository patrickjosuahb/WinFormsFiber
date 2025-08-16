package address_service

import (
	"errors"

	"github.com/pat530/01-fiber/model"
	"github.com/pat530/01-fiber/repository"
)

// Helper to convert Address struct to map
func addressToMap(address model.Address) map[string]interface{} {
	return map[string]interface{}{
		"addressId": address.ID,
		"barangay":  address.Barangay,
		"city":      address.City,
		"country":   address.Country,
		"createdAt": address.CreatedAt,
		"updatedAt": address.UpdatedAt,
	}
}

// Validation and database insertion
func CreateAddress(address *model.Address) error {
	// Validation
	if address.Barangay == "" || address.City == "" || address.Country == "" {
		return errors.New("all fields (barangay, city, country) are required")
	}

	// Save to DB using generic function
	return repository.CreateRecord(address)
}

// Showing all the address
func GetAllAddress() ([]map[string]interface{}, error) {
	var addresses []model.Address

	// Use helper function to fetch all records
	if err := repository.FindAllRecords(&addresses); err != nil {
		return nil, err
	}

	// Convert each struct into a map
	var result []map[string]interface{}
	for _, n := range addresses {
		result = append(result, addressToMap(n))
	}

	return result, nil
}

// Showing specific address
func GetAddress(addressId string) (map[string]interface{}, error) {
	var address model.Address

	// Use helper function to fetch record by ID
	if err := repository.FindRecordByID(&address, addressId); err != nil {
		return nil, err
	}

	return addressToMap(address), nil
}

// Changing the address
func UpdateAddress(addressId string, updatedData model.Address) (map[string]interface{}, error) {
	var address model.Address

	// First, check if record exists
	if err := repository.FindRecordByID(&address, addressId); err != nil {
		return nil, err
	}

	// Update the record using helper
	if err := repository.UpdateRecord(&updatedData, addressId); err != nil {
		return nil, err
	}

	// Fetch updated record
	if err := repository.FindRecordByID(&address, addressId); err != nil {
		return nil, err
	}

	return addressToMap(address), nil
}

// Deleting the address
func DeleteAddress(addressId string) (map[string]interface{}, error) {
	var address model.Address

	// First, find the record
	if err := repository.FindRecordByID(&address, addressId); err != nil {
		return nil, err
	}

	// Delete the record using helper
	if err := repository.DeleteRecord(&model.Address{}, addressId); err != nil {
		return nil, err
	}

	return addressToMap(address), nil
}
