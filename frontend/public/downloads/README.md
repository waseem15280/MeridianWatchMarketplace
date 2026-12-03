# Seller Connect Mobile Downloads

Place the signed release Android APK at:

```
frontend/public/downloads/seller-connect.apk
```

Build the APK from `seller-connect/`:

```bash
eas build -p android --profile production-apk
```

Once placed here, `https://thcwatches.com/downloads/seller-connect.apk` will be served directly by the frontend web app.
