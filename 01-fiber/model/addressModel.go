package model

import (
	"time"

	"github.com/pat530/01-fiber/utils"
	"gorm.io/gorm"
)

type Address struct {
	ID        string    `gorm:"primaryKey;size:6" json:"id"`
	Barangay  string    `json:"barangay"`
	City      string    `json:"city"`
	Country   string    `json:"country"`
	CreatedAt time.Time `json:"created_at"`
	UpdatedAt time.Time `json:"updated_at"`
}

func (n *Address) BeforeCreate(db *gorm.DB) (err error) {
	for {
		newID := utils.GenerateRandomID(6)
		var count int64
		db.Model(&Address{}).Where("id = ?", newID).Count(&count)
		if count == 0 {
			n.ID = newID
			break
		}
	}
	return nil
}
