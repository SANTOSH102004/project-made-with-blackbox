# MyMvcApp - ASP.NET Core MVC Product Catalog

A modern, responsive ASP.NET Core MVC web application showcasing a product catalog with enhanced UI features.

## 🚀 Features

- **Responsive Design**: Mobile-first responsive layout using Bootstrap 5
- **Product Catalog**: Dynamic product listing with grid layout
- **Enhanced UI**: Modern styling with animations and hover effects
- **Interactive Elements**: Quick view modals and add-to-cart functionality
- **Performance Optimized**: Efficient rendering with section-based layouts

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core MVC (.NET 9)
- **Frontend**: Razor Views, Bootstrap 5, jQuery
- **Styling**: CSS3 with custom animations
- **Icons**: Bootstrap Icons
- **Animations**: AOS (Animate On Scroll) library

## 📁 Project Structure

```
MyMvcApp/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   ├── Product.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Index_Enhanced.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
├── Program.cs
└── MyMvcApp.csproj
```

## 🎯 Key Components

### Product Model
- **Name**: Product name
- **Description**: Product description
- **Price**: Product price
- **Category**: Product category
- **Id**: Unique identifier

### Views
- **Index.cshtml**: Basic product catalog view
- **Index_Enhanced.cshtml**: Enhanced view with modern UI and animations

### Layout Features
- **Responsive Navigation**: Bootstrap navbar with mobile support
- **Section Support**: Styles and Scripts sections for flexible content
- **Footer**: Consistent footer across all pages

## 🎨 UI Features

### Enhanced View (Index_Enhanced.cshtml)
- **Hero Section**: Eye-catching landing area with gradient background
- **Product Cards**: Modern card design with hover effects
- **Animations**: Smooth fade-in and float animations
- **Quick View**: Modal popup for product details
- **Statistics**: Animated counters for product metrics
- **Responsive Grid**: Adapts to different screen sizes

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK
- Visual Studio 2022 or VS Code

### Installation
1. Clone the repository
2. Navigate to the project directory
3. Run `dotnet restore` to install dependencies
4. Run `dotnet run` to start the application

### Development Server
The application will be available at `https://localhost:5001` or `http://localhost:5000`

## 📝 Usage

1. **Home Page**: Displays the product catalog
2. **Enhanced View**: Access the modern UI by navigating to the enhanced route
3. **Product Interaction**: Click on products for quick view or add to cart

## 🔧 Customization

### Adding New Products
Modify the `Product.cs` model and update the controller to include new products.

### Styling
- Edit `site.css` for global styles
- Use the `Styles` section in views for page-specific CSS
- Customize Bootstrap variables in `bootstrap.min.css`

### Layout Changes
- Modify `_Layout.cshtml` for global layout changes
- Add new sections as needed with `@section` blocks

## 📱 Responsive Design

The application is fully responsive and works on:
- Desktop computers
- Tablets
- Mobile phones

## 🧪 Testing

- **Unit Tests**: Add tests for controllers and models
- **Integration Tests**: Test view rendering and routing
- **UI Tests**: Verify responsive behavior across devices

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 🆘 Support

For questions or issues, please open an issue on the repository or contact the development team.

---

**Built with ❤️ using ASP.NET Core MVC**
