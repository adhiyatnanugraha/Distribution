#!/bin/bash

echo "Installing pre-push hook..."

# Copy pre-push to .git/hooks folder (relative path like in your original script)
cp pre-push ../../.git/hooks/pre-push

# Make the hook executable
chmod +x ../../.git/hooks/pre-push

# Optional: Convert to LF if dos2unix is available
if command -v dos2unix >/dev/null 2>&1; then
  dos2unix ../../.git/hooks/pre-push
fi

echo "✅ Pre-push hook installed successfully."
read -p "Press Enter to continue..."
