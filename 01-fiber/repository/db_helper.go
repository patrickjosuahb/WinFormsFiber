// repository/db_helper.go
package repository

import (
	"github.com/pat530/01-fiber/config"
)

// Create record in any table
func CreateRecord(model interface{}) error {
	return config.DB.Create(model).Error
}

// Find all records from any table
func FindAllRecords(model interface{}) error {
	return config.DB.Find(model).Error
}

// Find one record by ID
func FindRecordByID(model interface{}, id interface{}) error {
	return config.DB.Where("id = ?", id).First(model).Error
}

// Update record (pass in an existing struct with updated values)
func UpdateRecord(model interface{}, id interface{}) error {
	return config.DB.Model(model).Where("id = ?", id).Updates(model).Error
}

// Delete record
func DeleteRecord(model interface{}, id interface{}) error {
	return config.DB.Where("id = ?", id).Delete(model).Error
}
