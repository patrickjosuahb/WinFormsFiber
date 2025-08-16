package name_service

import (
	"errors"

	"github.com/pat530/01-fiber/model"
	"github.com/pat530/01-fiber/repository"
)

// Helper to convert Names struct to map
func namesToMap(name model.Name) map[string]interface{} {
	return map[string]interface{}{
		"nameId":     name.ID,
		"firstname":  name.FirstName,
		"middlename": name.MiddleName,
		"lastname":   name.LastName,
		"createdAt":  name.CreatedAt,
		"updatedAt":  name.UpdatedAt,
	}
}

// Validation and database insertion
func CreateName(name *model.Name) error {
	// Validation
	if name.FirstName == "" || name.MiddleName == "" || name.LastName == "" {
		return errors.New("all fields (firstname, middlename, lastname) are required")
	}

	// Save to DB using generic function
	return repository.CreateRecord(name)
}

// Showing all the names
func GetAllNames() ([]map[string]interface{}, error) {
	var names []model.Name

	// Use helper function to fetch all records
	if err := repository.FindAllRecords(&names); err != nil {
		return nil, err
	}

	// Convert each struct into a map
	var result []map[string]interface{}
	for _, n := range names {
		result = append(result, namesToMap(n))
	}

	return result, nil
}

// Showing specific name
func GetName(nameId string) (map[string]interface{}, error) {
	var name model.Name

	// Use helper function to fetch record by ID
	if err := repository.FindRecordByID(&name, nameId); err != nil {
		return nil, err
	}

	return namesToMap(name), nil
}

// Changing the name
func UpdateName(nameId string, updatedData model.Name) (map[string]interface{}, error) {
	var name model.Name

	// First, check if record exists
	if err := repository.FindRecordByID(&name, nameId); err != nil {
		return nil, err
	}

	// Update the record using helper
	if err := repository.UpdateRecord(&updatedData, nameId); err != nil {
		return nil, err
	}

	// Fetch updated record
	if err := repository.FindRecordByID(&name, nameId); err != nil {
		return nil, err
	}

	return namesToMap(name), nil
}

// Deleting the name
func DeleteName(nameId string) (map[string]interface{}, error) {
	var name model.Name

	// First, find the record
	if err := repository.FindRecordByID(&name, nameId); err != nil {
		return nil, err
	}

	// Delete the record using helper
	if err := repository.DeleteRecord(&model.Address{}, nameId); err != nil {
		return nil, err
	}

	return namesToMap(name), nil
}
