package config

import (
	"fmt"
	"log"
	"os"

	"github.com/joho/godotenv"
	"github.com/pat530/01-fiber/model"
	"gorm.io/driver/sqlserver"
	"gorm.io/gorm"
)

// instance of the gorm database
var DB *gorm.DB

func ConnectDB() {

	//get the .env files
	godotenv.Load()

	//connect to the sql server
	connection := fmt.Sprintf("sqlserver://%v:%v@%v:%v?database=%v", os.Getenv("DB_USERNAME"), os.Getenv("DB_PASSWORD"), os.Getenv("DB_HOST"), os.Getenv("DB_PORT"), os.Getenv("DB_NAME"))
	var err error
	DB, err = gorm.Open(sqlserver.Open(connection), &gorm.Config{})

	// output error if the connection from the DB failed
	if err != nil {
		log.Fatal("db connection failed")
	}

	//Auto migrate the model schema
	//AutoMigrate(DB)
}

func AutoMigrate(connection *gorm.DB) {
	connection.Debug().AutoMigrate(
		&model.Name{},
		&model.Address{},
	)
}
