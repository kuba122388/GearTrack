import '../../domain/entities/user_entity.dart';

/// JSON model — maps the GraphQL getUser response.
/// Matches C# UserProfileDto:
///   Email, FirstName, LastName, City
class UserModel {
  const UserModel({
    required this.id,
    required this.email,
    required this.firstName,
    required this.lastName,
    this.city,
  });

  final String id;
  final String email;
  final String firstName;
  final String lastName;
  final String? city;

  factory UserModel.fromJson(Map<String, dynamic> json) => UserModel(
    id:        json['id'] as String,
    email:     json['email'] as String,
    firstName: json['firstName'] as String,
    lastName:  json['lastName'] as String,
    city:      json['city'] as String?,
  );

  /// Convert to domain entity (no framework deps).
  UserEntity toEntity() => UserEntity(
    id:        id,
    email:     email,
    firstName: firstName,
    lastName:  lastName,
    city:      city,
  );
}