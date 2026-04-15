#include <Wire.h>
#include <Adafruit_PN532.h>

#define SDA_PIN 21
#define SCL_PIN 22

Adafruit_PN532 nfc(SDA_PIN, SCL_PIN);

void setup(void) {
  Serial.begin(115200);
  nfc.begin();

  if (!nfc.getFirmwareVersion()) {
    while (1);
  }

  nfc.SAMConfig();
}

void loop(void) {
  uint8_t success;
  uint8_t uid[7];
  uint8_t uidLength;

  success = nfc.readPassiveTargetID(PN532_MIFARE_ISO14443A, uid, &uidLength);

  if (success) {

    String hex = "";
    String bin = "";
    unsigned long dec = 0;

    for (uint8_t i = 0; i < uidLength; i++) {

      // HEX
      if (uid[i] < 0x10) hex += "0";
      hex += String(uid[i], HEX);
      if (i < uidLength - 1) hex += ":";

      // DECIMAL
      dec = (dec << 8) | uid[i];

      // BINARIO
      for (int j = 7; j >= 0; j--) {
        bin += String(bitRead(uid[i], j));
      }
      bin += " ";
    }

    Serial.print("HEX=");
    Serial.print(hex);
    Serial.print("|DEC=");
    Serial.print(dec);
    Serial.print("|BIN=");
    Serial.println(bin);

    delay(2000);
  }
}