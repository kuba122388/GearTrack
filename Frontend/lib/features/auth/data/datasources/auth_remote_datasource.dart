import 'package:graphql_flutter/graphql_flutter.dart';
import '../../../../core/error/failures.dart';
import '../models/user_model.dart';

abstract class AuthRemoteDataSource {
  Future<String> login(String email, String password);
  Future<String> register(String email, String password, String firstName, String lastName, String? city);
  Future<UserModel> getUserProfile(String userId);
}

class AuthRemoteDataSourceImpl implements AuthRemoteDataSource {
  const AuthRemoteDataSourceImpl(this._client);
  final GraphQLClient _client;

  // ── Mutations ───────────────────────────────
  static const _loginMutation = r'''
    mutation Login($email: String!, $password: String!) {
      login(input: { email: $email, password: $password }) {
        token
        isSuccess
        error { code message }
      }
    }
  ''';

  static const _registerMutation = r'''
    mutation RegisterUser(
      $email: String!, $password: String!,
      $firstName: String!, $lastName: String!, $city: String
    ) {
      registerUser(input: {
        email: $email, password: $password,
        firstName: $firstName, lastName: $lastName, city: $city
      }) {
        userId
        isSuccess
        error { code message }
      }
    }
  ''';

  static const _userQuery = r'''
    query GetUser($userId: String!) {
      user(userId: $userId) {
        id email firstName lastName city
      }
    }
  ''';

  // ── login ────────────────────────────────────
  @override
  Future<String> login(String email, String password) async {
    final result = await _client.mutate(
      MutationOptions(
        document: gql(_loginMutation),
        variables: {'email': email, 'password': password},
      ),
    );

    if (result.hasException) throw const ServerFailure();

    final data = result.data!['login'];
    if (data['isSuccess'] != true) {
      throw AuthFailure(data['error']['message'] as String);
    }

    return data['token'] as String;
  }

  // ── register ─────────────────────────────────
  @override
  Future<String> register(String email, String password,
      String firstName, String lastName, String? city) async {
    final result = await _client.mutate(
      MutationOptions(
        document: gql(_registerMutation),
        variables: {
          'email': email, 'password': password,
          'firstName': firstName, 'lastName': lastName,
          'city': city,
        },
      ),
    );

    if (result.hasException) throw const ServerFailure();

    final data = result.data!['registerUser'];
    if (data['isSuccess'] != true) {
      throw ValidationFailure(data['error']['message'] as String);
    }

    return data['userId'] as String;
  }

  // ── getUserProfile ────────────────────────────
  @override
  Future<UserModel> getUserProfile(String userId) async {
    final result = await _client.query(
      QueryOptions(
        document: gql(_userQuery),
        variables: {'userId': userId},
      ),
    );

    if (result.hasException) throw const ServerFailure();

    return UserModel.fromJson(
      result.data!['user'] as Map<String, dynamic>,
    );
  }
}