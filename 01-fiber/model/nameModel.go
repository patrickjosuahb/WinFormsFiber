package model

import (
	"time"

	"github.com/pat530/01-fiber/utils"
	"gorm.io/gorm"
)

type Name struct {
	ID         string    `gorm:"primaryKey;size:6" json:"id"`
	FirstName  string    `json:"firstname"`
	MiddleName string    `json:"middlename"`
	LastName   string    `json:"lastname"`
	CreatedAt  time.Time `json:"created_at"`
	UpdatedAt  time.Time `json:"updated_at"`
}

// Generate a random 6 digit character ID
func (n *Name) BeforeCreate(db *gorm.DB) (err error) {
	for {
		newID := utils.GenerateRandomID(6)
		var count int64
		db.Model(&Name{}).Where("id = ?", newID).Count(&count)
		if count == 0 {
			n.ID = newID
			break
		}
	}
	return nil
}
